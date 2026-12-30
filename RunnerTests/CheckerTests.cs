using FluentAssertions;
using Runner;
using Runner.Resources;
using Spectre.Console;

namespace RunnerTests;

public sealed class CompilerTests {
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
    var checker = new Compiler();
    var expectation = expected is null ? Option<string>.None : new Option<string>(expected);

    checker.ValidateOutput(exitCode, actual, expectation).Passed.Should().Be(passes);
  }

  [Fact]
  public void PrintResult_Mismatch_PrintsExpectedValueLiterally() {
    using var output = new StringWriter();
    var display = new SpectreRunnerDisplay(AnsiConsole.Create(new AnsiConsoleSettings { Out = new AnsiConsoleOutput(output) }));
    var result = new Compiler().ValidateOutput(0, "wrong", new Option<string>("[hello] {0}"));

    result.Status.Should().Be(CheckStatus.OutputMismatch);
    display.PrintResult(new Exercise { Path = "example.cs", Hint = "" }, result);
    output.ToString().Should().Contain("[hello] {0}");
  }

  [Theory]
  [InlineData("no newline")]
  [InlineData("first\n\n")]
  [InlineData("[green]literal[/]")]
  public void PrintResult_Passed_PreservesProgramOutput(string actual) {
    using var output = new StringWriter();
    var console = AnsiConsole.Create(new AnsiConsoleSettings { Out = new AnsiConsoleOutput(output) });
    var result = new Compiler().ValidateOutput(0, actual, Option<string>.None);

    new SpectreRunnerDisplay(console).PrintResult(new Exercise { Path = "a.cs", Hint = "" }, result);

    output.ToString().Should().Be(actual);
  }

  [Theory]
  [InlineData("intro/example.cs", "Console.WriteLine(unknown);", "CS0103")]
  [InlineData("22_nullable/example.cs", "string name = null; Console.WriteLine(name);", "CS8600")]
  public async Task Compile_InvalidSourceOrStrictNullableWarning_ReportsDiagnostic(
      string path, string source, string diagnostic) {
    var exercise = new Exercise { Path = path, Hint = "" };

    var result = await new Compiler().Compile(exercise, path, source);

    result.Status.Should().Be(CheckStatus.CompilationFailed);
    result.Diagnostics.Should().Contain(d => d.Id == diagnostic && d.IsError && d.Source!.Line == 1);
  }

  [Fact]
  public async Task Compile_UnknownName_CapturesPhysicalLinesAndTokenSpan() {
    var exercise = new Exercise { Path = "a.cs", Hint = "" };
    const string source = "// before\r\n\tConsole.WriteLine(missing);\r\n// after";

    var result = await new Compiler().Compile(exercise, exercise.Path, source);

    var diagnostic = result.Diagnostics.Should().ContainSingle().Which;
    diagnostic.Id.Should().Be("CS0103");
    diagnostic.Source.Should().Be(new SourceExcerpt(2, 20, 7, "\tConsole.WriteLine(missing);",
                                                     "// before", "// after"));
  }

  [Fact]
  public async Task Compile_EmptySource_DoesNotInventASourceLocation() {
    var exercise = new Exercise { Path = "empty.cs", Hint = "" };

    var result = await new Compiler().Compile(exercise, exercise.Path, "");

    result.Diagnostics.Should().Contain(d => d.Id == "CS5001" && d.Source == null);
  }

  [Theory]
  [InlineData("\t", 80)]
  [InlineData("/* 世界 */ ", 80)]
  [InlineData("Console.WriteLine(veryLongName + anotherLongName + ", 36)]
  public void DiagnosticRenderer_AlignsMarkerWithVisibleToken(string prefix, int width) {
    var source = new SourceExcerpt(1, prefix.Length + 1, 4, prefix + "name;", null, null);
    var error = new ExerciseDiagnostic("CS0103", "Unknown name", true, source);

    var lines = new DiagnosticRenderer().Lines([error], null, width).Select(line => line.Text).ToArray();

    lines[1].Should().Contain("name").And.NotContain("\t");
    lines[1].GetCellWidth().Should().BeLessThanOrEqualTo(width);
    var column = lines[1][..lines[1].IndexOf("name", StringComparison.Ordinal)].GetCellWidth();
    lines[2].IndexOf('^').Should().Be(column);
    lines[2].Should().EndWith("^^^^");
  }

  [Fact]
  public async Task Compile_MissingSemicolon_MarksInsertionAtEndOfLastLine() {
    var exercise = new Exercise { Path = "last.cs", Hint = "" };
    const string source = "Console.WriteLine(1)";

    var result = await new Compiler().Compile(exercise, exercise.Path, source);

    var error = result.Diagnostics.Should().ContainSingle(d => d.Id == "CS1002").Which;
    var lines = new DiagnosticRenderer().Lines([error], exercise.Path, 80).ToArray();
    lines[0].Text.Should().StartWith("last.cs(1,21): error CS1002");
    lines[1].Text.Should().EndWith(source);
    lines[2].Text.IndexOf('^').Should().Be(lines[1].Text.Length);
  }

  [Fact]
  public void DiagnosticRenderer_RepeatedCode_ExplainsOnceAndRetainsBothMessages() {
    var first = new ExerciseDiagnostic("CS8602", "first warning", false, null);
    var second = first with { Message = "second warning" };

    var lines = new DiagnosticRenderer().Lines([first, second], null, 80).Select(line => line.Text).ToArray();

    lines.Should().ContainSingle(line => line == Strings.Guidance);
    lines.Should().ContainInOrder("warning CS8602: first warning", "warning CS8602: second warning");
    lines.Should().Contain(line => line.Contains("null"));
  }

  [Fact]
  public void DiagnosticRenderer_UnmappedCode_PreservesLiteralSourceWithoutInventingAdvice() {
    var source = new SourceExcerpt(1, 7, 1, "items[0]", null, null);
    var error = new ExerciseDiagnostic("CS9999", "check [0]", true, source);

    var lines = new DiagnosticRenderer().Lines([error], null, 80).Select(line => line.Text).ToArray();

    lines.Should().NotContain(Strings.Guidance);
    lines[0].Should().Contain("CS9999: check [0]");
    lines[1].Should().EndWith("items[0]");
  }
}
