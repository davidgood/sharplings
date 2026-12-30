using System.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Runner.Resources;

namespace Runner;

internal interface ICompiler {
  Task<CheckResult> Compile(Exercise exercise, string path, string source);
}

internal sealed class Compiler : ICompiler {
  // Match the console SDK's implicit imports without modifying exercise line numbers.
  private static readonly SyntaxTree Imports = CSharpSyntaxTree.ParseText("""
                                                                          global using System;
                                                                          global using System.IO;
                                                                          global using System.Linq;
                                                                          global using System.Collections.Generic;
                                                                          global using System.Net.Http;
                                                                          global using System.Threading;
                                                                          global using System.Threading.Tasks;
                                                                          """);

  // The course ships the same file so that editors can resolve Check.
  private static readonly SyntaxTree CheckHelper = LoadCheckHelper();

  private static readonly MetadataReference[] References = [
    .. ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
                                                                   .Where(p => Path.GetDirectoryName(p) ==
                                                                               Path.GetDirectoryName(typeof(object)
                                                                                     .Assembly.Location))
                                                                   .Select(p => MetadataReference.CreateFromFile(p))
  ];

  public async Task<CheckResult> Compile(Exercise exercise, string path, string source) {
    var compilationOptions = new CSharpCompilationOptions(OutputKind.ConsoleApplication,
                                                          nullableContextOptions: NullableContextOptions.Enable,
                                                          generalDiagnosticOption: exercise.Path.StartsWith("22_")
                                                            ? ReportDiagnostic.Error
                                                            : ReportDiagnostic.Default);

    var student = CSharpSyntaxTree.ParseText(source, path: path);
    var compilation = CSharpCompilation.Create("Student", [Imports, CheckHelper, student], References, compilationOptions);

    var workingDirectory = Directory.CreateTempSubdirectory("sharplings-");

    try {
      var compilationResult = compilation.Emit(Path.Combine(workingDirectory.FullName, "Student.dll"));

      var diagnostics = compilationResult.Diagnostics
        .Where(d => d.Severity >= DiagnosticSeverity.Warning)
        .OrderByDescending(d => d.Severity)
        .Take(8)
        .Select(d => new ExerciseDiagnostic(d.Id, d.GetMessage(), d.Severity == DiagnosticSeverity.Error,
                                             Excerpt(student, d.Location)))
        .ToArray();

      if (!compilationResult.Success)
        return new CheckResult(CheckStatus.CompilationFailed) { Diagnostics = diagnostics };

      //
      //  Code compiled successfully, try to run it
      //
      const string runtimeConfig = """
                                   {
                                     "runtimeOptions":{
                                       "tfm":"net11.0",
                                       "framework":{
                                         "name":"Microsoft.NETCore.App",
                                         "version":"11.0.0"
                                       }
                                     }
                                   }
                                   """;
      await File.WriteAllTextAsync(Path.Combine(workingDirectory.FullName, "Student.runtimeconfig.json"),
                                   runtimeConfig);

      var result = await Run(workingDirectory.FullName, exercise.Expected);
      return result with { Diagnostics = diagnostics };
    }
    finally {
      await DeleteWorkingDirectory(workingDirectory);
    }
  }

  internal async Task DeleteWorkingDirectory(DirectoryInfo directory) {
    const int sharingViolation = 32;
    const int lockViolation = 33;
    const int directoryNotEmpty = 145;

    // Windows can briefly retain the student assembly after a forced exit.
    // Retry for at most 775 ms of backoff, then surface the original OS error.
    for (var attempt = 0; ; attempt++) {
      try {
        directory.Delete(recursive: true);
        return;
      }
      catch (Exception ex) when (OperatingSystem.IsWindows() && attempt < 5 &&
                                 (ex is UnauthorizedAccessException ||
                                  ex is IOException && (ex.HResult & 0xffff) is
                                    sharingViolation or lockViolation or directoryNotEmpty)) {
        await Task.Delay(25 << attempt);
      }
    }
  }

  private static SyntaxTree LoadCheckHelper() {
    using var stream = typeof(Compiler).Assembly.GetManifestResourceStream("Check.cs")!;
    using var reader = new StreamReader(stream);
    return CSharpSyntaxTree.ParseText(reader.ReadToEnd(), path: "Check.cs");
  }

  private SourceExcerpt? Excerpt(SyntaxTree student, Location location) {
    if (location.SourceTree != student) return null;

    var span = location.SourceSpan;
    var lines = student.GetText().Lines;
    var line = lines.GetLineFromPosition(span.Start);
    var index = line.LineNumber;
    return new SourceExcerpt(index + 1, span.Start - line.Start + 1,
                             Math.Min(span.Length, line.End - span.Start), line.ToString(),
                             index > 0 ? lines[index - 1].ToString() : null,
                             index + 1 < lines.Count ? lines[index + 1].ToString() : null);
  }

  private async Task<CheckResult> Run(string directory, Option<string> expected) {
    using var child = Process.Start(new ProcessStartInfo("dotnet", "Student.dll") {
      WorkingDirectory       = directory,
      RedirectStandardInput  = true,
      RedirectStandardOutput = true,
      RedirectStandardError  = true,
      UseShellExecute        = false,
      // Check.cs runs inside the student's program, which has no access to localized strings, so 
      // pass them as environment variables.
      Environment = {
        ["SHARPLINGS_CHECK_FAILED"]       = Strings.CheckFailed,
        ["SHARPLINGS_CHECK_NO_EXCEPTION"] = Strings.CheckNoException
      }
    })!;
    child.StandardInput.Close();
    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(4));

    var streams = Task.WhenAll(Read(child.StandardOutput, timeout), Read(child.StandardError, timeout));
    try {
      await child.WaitForExitAsync(timeout.Token);
      var output = await streams;
      timeout.Token.ThrowIfCancellationRequested();
      return ValidateOutput(child.ExitCode, output[0], expected) with { StandardError = output[1] };
    }
    catch (OperationCanceledException) when (timeout.IsCancellationRequested) {
      if (!child.HasExited) child.Kill(entireProcessTree: true);
      await child.WaitForExitAsync();
      // Cancellation can interrupt the process wait before both pipe reads finish.
      try {
        await streams;
      }
      catch (OperationCanceledException) when (streams.IsCanceled) {
        // The same limit cancels both readers.
      }
      return new CheckResult(CheckStatus.LimitExceeded);
    }
  }

  internal CheckResult ValidateOutput(int exitCode, string actual, Option<string> expected) {
    if (exitCode != 0)
      return new CheckResult(CheckStatus.RuntimeError, actual) { ExitCode = exitCode };

    return expected.Match(
      some: value => actual.ReplaceLineEndings("\n").TrimEnd('\n') == value
        ? new CheckResult(CheckStatus.Passed, actual)
        : new CheckResult(CheckStatus.OutputMismatch, actual) { Expected = value },
      none: () => new CheckResult(CheckStatus.Passed, actual));
  }

  private async Task<string> Read(StreamReader stream, CancellationTokenSource timeout) {
    var buffer = new char[16384];
    var n      = await stream.ReadBlockAsync(buffer.AsMemory(), timeout.Token);
    if (n < buffer.Length) return new string(buffer, 0, n);
    await timeout.CancelAsync();
    return string.Empty;
  }
}
