using System.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Runner.Resources;
using Spectre.Console;

namespace Runner;

internal static class Checker {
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

  private static readonly MetadataReference[] References = [
    .. ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
                                                                   .Where(p => Path.GetDirectoryName(p) ==
                                                                               Path.GetDirectoryName(typeof(object)
                                                                                     .Assembly.Location))
                                                                   .Select(p => MetadataReference.CreateFromFile(p))
  ];

  public static async Task<bool> Compile(Exercise exercise, string path, string source) {
    var compilationOptions = new CSharpCompilationOptions(OutputKind.ConsoleApplication,
                                                          nullableContextOptions: NullableContextOptions.Enable,
                                                          generalDiagnosticOption: exercise.Path.StartsWith("22_")
                                                            ? ReportDiagnostic.Error
                                                            : ReportDiagnostic.Default);

    var compilation = CSharpCompilation.Create("Student",
                                               [Imports, CSharpSyntaxTree.ParseText(source, path: path)],
                                               References, compilationOptions);

    var workingDirectory = Directory.CreateTempSubdirectory("sharplings-");

    try {
      var compilationResult = compilation.Emit(Path.Combine(workingDirectory.FullName, "Student.dll"));

      // Collect any compilation errors
      foreach (var diagnostic in compilationResult.Diagnostics.Where(d => d.Severity >= DiagnosticSeverity.Warning)
                                                  .Take(8))
        AnsiConsole.MarkupLineInterpolated($"[Red1]{diagnostic}[/]");

      if (!compilationResult.Success) return false;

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

      var expected = exercise.Expected.Match(
                                      some: e => e,
                                      none: () => Strings.NoExpectedResults
                                     );

      return await Run(workingDirectory.FullName, expected);
    }
    finally {
      workingDirectory.Delete(true);
    }
  }

  private static async Task<bool> Run(string directory, string? expected) {
    using var child = Process.Start(new ProcessStartInfo("dotnet", "Student.dll") {
      WorkingDirectory       = directory,
      RedirectStandardInput  = true,
      RedirectStandardOutput = true,
      RedirectStandardError  = true,
      UseShellExecute        = false
    })!;
    child.StandardInput.Close();
    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(4));

    try {
      var streams = Task.WhenAll(
                      Read(child.StandardOutput, timeout), 
                                 Read(child.StandardError, timeout));
      await child.WaitForExitAsync(timeout.Token);
      var output = await streams;
      timeout.Token.ThrowIfCancellationRequested();
      Console.Write(output[0]);
      Console.Write(output[1]);
      if (child.ExitCode != 0) return false;
      if (expected == null || output[0].ReplaceLineEndings("\n").TrimEnd('\n') == expected)
        return true;
      Console.WriteLine(Strings.ExpectedOutput + Environment.NewLine, expected);
      return false;
    }
    catch (OperationCanceledException) {
      if (!child.HasExited) child.Kill(true);
      await child.WaitForExitAsync(timeout.Token);
      Console.WriteLine(Strings.TimeoutMessage);
      return false;
    }
  }
  
  private static async Task<string> Read(StreamReader stream, CancellationTokenSource timeout) {
    var buffer = new char[16384];
    var n      = await stream.ReadBlockAsync(buffer.AsMemory(), timeout.Token);
    if (n < buffer.Length) return new string(buffer, 0, n);
    await timeout.CancelAsync();
    return string.Empty;
  }
}