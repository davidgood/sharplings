using FluentAssertions;
using Runner;
using Spectre.Console;

namespace RunnerTests;

public sealed class CheckerTests {
  [Theory]
  [InlineData(0, "anything", null, true)]
  [InlineData(1, "anything", null, false)]
  [InlineData(1, "hello", "hello", false)]
  [InlineData(0, "hello\r\nworld\r\n", "hello\nworld", true)]
  [InlineData(0, "abc\n\n", "abc", true)]
  [InlineData(0, "a\rb", "a\nb", true)]
  [InlineData(0, "Hello", "hello", false)]
  [InlineData(0, "abc \n", "abc", false)]
  [InlineData(0, "\nabc", "abc", false)]
  [InlineData(0, "wrong", "hello", false)]
  [InlineData(0, "unexpected", "", false)]
  [InlineData(0, "", "", true)]
  public void ValidateOutput_ExitCodeAndExpectedText_DetermineResult(
      int exitCode, string actual, string? expected, bool passes) {
    var console = AnsiConsole.Create(new AnsiConsoleSettings { Out = new AnsiConsoleOutput(TextWriter.Null) });
    var checker = new Checker(console);
    var expectation = expected is null ? Option<string>.None : new Option<string>(expected);

    checker.ValidateOutput(exitCode, actual, expectation).Should().Be(passes);
  }

  [Fact]
  public void ValidateOutput_Mismatch_PrintsExpectedValueLiterally() {
    using var output = new StringWriter();
    var checker = new Checker(AnsiConsole.Create(new AnsiConsoleSettings { Out = new AnsiConsoleOutput(output) }));

    checker.ValidateOutput(0, "wrong", new Option<string>("[hello] {0}")).Should().BeFalse();
    output.ToString().Should().Contain("[hello] {0}");
  }

  [Theory]
  [InlineData("intro/example.cs", "Console.WriteLine(unknown);", "CS0103")]
  [InlineData("22_nullable/example.cs", "string name = null; Console.WriteLine(name);", "CS8600")]
  public async Task Compile_InvalidSourceOrStrictNullableWarning_ReportsDiagnostic(
      string path, string source, string diagnostic) {
    using var output = new StringWriter();
    var checker = new Checker(AnsiConsole.Create(new AnsiConsoleSettings { Out = new AnsiConsoleOutput(output) }));
    var exercise = new Exercise { Path = path, Hint = "" };

    (await checker.Compile(exercise, path, source)).Should().BeFalse();
    output.ToString().Should().Contain(diagnostic);
  }
}
