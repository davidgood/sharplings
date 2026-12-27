using System.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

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

    private static readonly MetadataReference[] References =
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
                                                                    .Where(p => Path.GetDirectoryName(p) ==
                                                                               Path.GetDirectoryName(typeof(object)
                                                                                           .Assembly.Location))
                                                                    .Select(p => MetadataReference.CreateFromFile(p))
                                                                    .ToArray();

    public static async Task<bool> Check(Exercise exercise, string path, string source) {
        var options = new CSharpCompilationOptions(OutputKind.ConsoleApplication,
                                                   nullableContextOptions: NullableContextOptions.Enable,
                                                   generalDiagnosticOption: exercise.Path.StartsWith("22_")
                                                       ? ReportDiagnostic.Error
                                                       : ReportDiagnostic.Default);
        var compilation = CSharpCompilation.Create("Student",
                                                   [Imports, CSharpSyntaxTree.ParseText(source, path: path)],
                                                   References, options);
        var work = Directory.CreateTempSubdirectory("sharplings-");
        try
        {
            var result = compilation.Emit(Path.Combine(work.FullName, "Student.dll"));
            foreach (var diagnostic in result.Diagnostics.Where(d => d.Severity >= DiagnosticSeverity.Warning).Take(8))
                Console.WriteLine(diagnostic);
            if (!result.Success) return false;
            File.WriteAllText(Path.Combine(work.FullName, "Student.runtimeconfig.json"),
                              """{"runtimeOptions":{"tfm":"net11.0","framework":{"name":"Microsoft.NETCore.App","version":"11.0.0"}}}""");
            return await Run(work.FullName, exercise.Expected);
        }
        finally
        {
            work.Delete(true);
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

        async Task<string> Read(StreamReader stream) {
            var buffer = new char[16384];
            var n      = await stream.ReadBlockAsync(buffer.AsMemory(), timeout.Token);
            if (n < buffer.Length) return new string(buffer, 0, n);
            timeout.Cancel();
            return "";
        }

        try
        {
            var streams = Task.WhenAll(Read(child.StandardOutput), Read(child.StandardError));
            await child.WaitForExitAsync(timeout.Token);
            var output = await streams;
            timeout.Token.ThrowIfCancellationRequested();
            Console.Write(output[0]);
            Console.Write(output[1]);
            if (child.ExitCode != 0) return false;
            if (expected == null || output[0].ReplaceLineEndings("\n").TrimEnd('\n') == expected)
                return true;
            Console.WriteLine($"Expected output:\n{expected}");
            return false;
        }
        catch (OperationCanceledException)
        {
            if (!child.HasExited) child.Kill(true);
            await child.WaitForExitAsync();
            Console.WriteLine("Time or output limit exceeded. Check for an infinite loop.");
            return false;
        }
    }
}