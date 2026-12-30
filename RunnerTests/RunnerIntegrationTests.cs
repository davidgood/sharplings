using System.Diagnostics;
using System.Text.Json;
using FluentAssertions;
using Runner;

namespace RunnerTests;

[Trait("Category", "Integration")]
public sealed class RunnerIntegrationTests {
  private Task<CheckResult> Compile(string source, string? expected = null) {
    var exercise = new Exercise {
      Path = "01_variables/student exercise.cs",
      Hint = "",
      Expected = expected is null ? Option<string>.None : new Option<string>(expected)
    };
    return new Compiler().Compile(exercise, exercise.Path, source);
  }

  [Fact]
  public async Task Compile_NativeLineEndings_MatchesLfAndPreservesStreams() {
    var result = await Compile("""
      Console.WriteLine("first");
      Console.Error.Write("diagnostic");
      Console.WriteLine("second");
      """, "first\nsecond");

    result.Status.Should().Be(CheckStatus.Passed);
    result.Output.Should().Be($"first{Environment.NewLine}second{Environment.NewLine}");
    result.StandardError.Should().Be("diagnostic");
  }

  [Fact]
  public async Task Compile_WrongOutput_ReturnsBothValues() {
    var result = await Compile("""Console.Write("Hello world");""", "Hello, world");

    result.Status.Should().Be(CheckStatus.OutputMismatch);
    result.Output.Should().Be("Hello world");
    result.Expected.Should().Be("Hello, world");
  }

  [Fact]
  public async Task Compile_NonzeroExitWithoutExpectation_ReportsExitCodeAndError() {
    var result = await Compile("""
      Console.Error.Write("failed");
      return 17;
      """);

    result.Status.Should().Be(CheckStatus.RuntimeError);
    result.ExitCode.Should().Be(17);
    result.StandardError.Should().Be("failed");
  }

  [Theory]
  [InlineData("Check.Equal(3, 1 + 1);", "1 + 1", "3", "2")]
  [InlineData("Check.Equal(\"a\", (string?)null);", "(string?)null", "\"a\"", "null")]
  [InlineData("Check.Sequence([1, 2], new[] { 1 });", "new[] { 1 }", "[1, 2]", "[1]")]
  [InlineData("Check.True(1 > 2);", "1 > 2", "true", "false")]
  [InlineData("Check.Throws<FormatException>(() => { });", "() => { }", "FormatException", "no exception")]
  public async Task Compile_FailedCheck_ReportsCodeAndBothValues(
      string source, string code, string expected, string actual) {
    var result = await Compile(source);

    result.Status.Should().Be(CheckStatus.RuntimeError);
    result.StandardError.ReplaceLineEndings("\n").Should()
          .Be($"Check failed: {code}\n  Expected: {expected}\n  Actual:   {actual}\n");
  }

  [Fact]
  public async Task Compile_SatisfiedChecks_Passes() {
    var result = await Compile("""
      Check.Equal(2, 1 + 1);
      Check.Sequence([1, 2], new List<int> { 1, 2 });
      Check.True(true);
      Check.Throws<FormatException>(() => int.Parse("x"));
      """);

    result.Status.Should().Be(CheckStatus.Passed);
  }

  [Fact]
  public async Task Compile_ReadLine_ReceivesEndOfInput() {
    var result = await Compile("""Console.Write(Console.ReadLine() ?? "closed");""", "closed");

    result.Status.Should().Be(CheckStatus.Passed);
    result.Output.Should().Be("closed");
  }

  [Fact]
  public async Task Compile_StudentCreatesFile_RemovesWorkingDirectoryAfterExit() {
    var result = await Compile("""
      File.WriteAllText("student file.txt", "temporary");
      Console.Write(Directory.GetCurrentDirectory());
      """);

    result.Status.Should().Be(CheckStatus.Passed);
    Path.IsPathFullyQualified(result.Output).Should().BeTrue();
    Path.GetFileName(result.Output).Should().StartWith("sharplings-");
    Directory.Exists(result.Output).Should().BeFalse();
  }

  [Theory]
  [InlineData("Out")]
  [InlineData("Error")]
  public async Task Compile_ExcessiveOutput_EnforcesLimitOnEitherStream(string stream) {
    var result = await Compile($"Console.{stream}.Write(new string('x', 20000));");

    result.Status.Should().Be(CheckStatus.LimitExceeded);
  }

  [Fact]
  public async Task DeleteWorkingDirectory_AssemblyHandleReleasedDuringCleanup_RemovesDirectory() {
    var directory = Directory.CreateTempSubdirectory("sharplings-lock-");
    try {
      Task cleanup;
      // Windows denies the first delete while this handle is open. Unix may unlink immediately.
      using (File.Create(Path.Combine(directory.FullName, "Student.dll"))) {
        cleanup = new Compiler().DeleteWorkingDirectory(directory);
      }

      await cleanup;
      Directory.Exists(directory.FullName).Should().BeFalse();
    }
    finally {
      if (Directory.Exists(directory.FullName)) directory.Delete(recursive: true);
    }
  }

  [Fact]
  public async Task Compile_OutputLimitWhileStillRunning_RemovesStudentDirectory() {
    var root = Directory.CreateTempSubdirectory("sharplings-limit-");
    try {
      var marker = Path.Combine(root.FullName, "working-directory.txt");
      var result = await Compile($$"""
        File.WriteAllText({{JsonSerializer.Serialize(marker)}}, Directory.GetCurrentDirectory());
        Console.Write(new string('x', 20000));
        await Task.Delay(12000);
        """);

      result.Status.Should().Be(CheckStatus.LimitExceeded);
      var directory = await File.ReadAllTextAsync(marker);
      Path.GetFileName(directory).Should().StartWith("sharplings-");
      Directory.Exists(directory).Should().BeFalse();
    }
    finally {
      root.Delete(recursive: true);
    }
  }

  [Fact]
  public async Task Compile_StudentExceedsTimeLimit_StopsExecution() {
    // A finite delay lets the test fail safely if the runner's four-second timeout breaks.
    var result = await Compile("await Task.Delay(12000);");

    result.Status.Should().Be(CheckStatus.LimitExceeded);
  }

  [Fact]
  public async Task Cli_InitWatchAndRestart_ResumesFromNestedDirectory() {
    var root = Directory.CreateTempSubdirectory("sharplings test ü-");
    try {
      await RunCommand(root.FullName, "init");
      var course = Path.Combine(root.FullName, "sharplings");
      var manifest = await File.ReadAllTextAsync(Path.Combine(course, "course.json"));
      var exercises = JsonSerializer.Deserialize<Exercise[]>(manifest)!;
      exercises.Should().OnlyContain(e => File.Exists(Path.Combine(course, e.Path)) && e.Hint.Length > 0);
      var first = Path.Combine(course, exercises[0].Path);
      var second = Path.Combine(course, exercises[1].Path);
      // Only execute programs controlled by this test, even in a locally edited course.
      await File.WriteAllTextAsync(first, """Console.WriteLine("first lesson");""");
      await File.WriteAllTextAsync(second, """Console.WriteLine("second lesson");""");

      var watch = await RunCommand(course, "watch", "n\nq\n");
      watch.Should().Contain("first lesson").And.Contain("second lesson");
      var progress = await File.ReadAllLinesAsync(Path.Combine(course, ".sharplings", "progress.txt"));
      progress.Should().ContainSingle().Which.Should().StartWith(exercises[0].Path + " ");

      var hint = await RunCommand(Path.GetDirectoryName(second)!, "hint");
      hint.Should().Contain(exercises[1].Hint);
    }
    finally {
      root.Delete(true);
    }
  }

  private async Task<string> RunCommand(string directory, string command, string input = "") {
    var start = new ProcessStartInfo("dotnet") {
      ArgumentList = { typeof(SharplingRunner).Assembly.Location, command },
      WorkingDirectory = directory,
      UseShellExecute = false,
      RedirectStandardInput = true,
      RedirectStandardOutput = true,
      RedirectStandardError = true
    };
    using var process = Process.Start(start)!;
    var output = process.StandardOutput.ReadToEndAsync();
    var error = process.StandardError.ReadToEndAsync();
    try {
      await process.StandardInput.WriteAsync(input);
      process.StandardInput.Close();
      await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(30));
    }
    finally {
      if (!process.HasExited) {
        process.Kill(entireProcessTree: true);
        await process.WaitForExitAsync();
      }
    }

    process.ExitCode.Should().Be(0, "the {0} command should succeed. stderr: {1}, stdout: {2}",
                                 command, await error, await output);
    return await output;
  }
}
