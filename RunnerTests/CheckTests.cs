using FluentAssertions;
using Runner;
using Runner.Resources;

namespace RunnerTests;

/// <summary>Check ends the process when it fails, so these tests run it the way an exercise does.</summary>
[Trait("Category", "Integration")]
public sealed class CheckTests {
  private Task<CheckResult> Run(string source, string path = "01_variables/check.cs") =>
    new Compiler().Compile(new Exercise { Path = path, Hint = "" }, path, source);

  [Theory]
  [InlineData("Check.Equal(3, 1 + 1);", "1 + 1", "3", "2")]
  [InlineData("Check.Equal(\"a\", (string?)null);", "(string?)null", "\"a\"", "null")]
  [InlineData("Check.Equal('a', 'b');", "'b'", "'a'", "'b'")]
  [InlineData("Check.Equal(true, false);", "false", "true", "false")]
  [InlineData("Check.Equal([1, 2], new List<int> { 2, 1 });", "new List<int> { 2, 1 }", "[1, 2]", "[2, 1]")]
  [InlineData("Check.Sequence([1, 2], new[] { 1 });", "new[] { 1 }", "[1, 2]", "[1]")]
  [InlineData("Check.Sequence([\"a\", null], new string?[0]);", "new string?[0]", "[\"a\", null]", "[]")]
  [InlineData("Check.Sequence([1], (int[]?)null);", "(int[]?)null", "[1]", "null")]
  [InlineData("Check.True(1 > 2);", "1 > 2", "true", "false")]
  [InlineData("Check.Throws<FormatException>(() => throw new TimeoutException());",
              "() => throw new TimeoutException()", "FormatException", "TimeoutException")]
  public async Task FailedCheck_ReportsCodeAndBothValues(
      string source, string code, string expected, string actual) {
    var result = await Run(source);

    result.Status.Should().Be(CheckStatus.RuntimeError);
    ShouldReport(result, code, expected, actual);
  }

  [Fact]
  public async Task Throws_NoException_ReportsLocalizedText() {
    var result = await Run("Check.Throws<FormatException>(() => { });");

    result.Status.Should().Be(CheckStatus.RuntimeError);
    ShouldReport(result, "() => { }", "FormatException", Strings.CheckNoException);
  }

  private static void ShouldReport(CheckResult result, string code, string expected, string actual) =>
    result.StandardError.ReplaceLineEndings("\n").Should()
          .Be(string.Format(Strings.CheckFailed, code, expected, actual).ReplaceLineEndings("\n") + "\n");

  [Fact]
  public async Task FailedCheck_CultureWithDecimalComma_PrintsDecimalPoint() {
    var result = await Run("""
      var culture = (System.Globalization.CultureInfo)System.Globalization.CultureInfo.InvariantCulture.Clone();
      culture.NumberFormat.NumberDecimalSeparator = ",";
      System.Globalization.CultureInfo.CurrentCulture = culture;
      Console.Write(1.5);
      Check.Equal(3.5, 2.5);
      """);

    result.Output.Should().Be("1,5");
    ShouldReport(result, "2.5", "3.5", "2.5");
  }

  [Fact]
  public async Task FailedCheck_StopsProgramAndKeepsEarlierOutput() {
    var result = await Run("""
      Console.Write("before");
      Check.True(false);
      Console.Write("after");
      """);

    result.ExitCode.Should().Be(1);
    result.Output.Should().Be("before");
  }

  [Fact]
  public async Task SatisfiedChecks_Pass() {
    var result = await Run("""
      Check.Equal(2, 1 + 1);
      Check.Equal(null, (int?)null);
      Check.Equal([1, 2], new List<int> { 1, 2 });
      Check.Sequence([1, 2], new List<int> { 1, 2 });
      Check.Sequence([[1], [2, 3]], new List<int[]> { new[] { 1 }, new[] { 2, 3 } });
      Check.True(true);
      Check.Throws<FormatException>(() => int.Parse("x"));
      Check.Throws<ArgumentException>(() => throw new ArgumentNullException());
      """);

    result.StandardError.Should().BeEmpty();
    result.Status.Should().Be(CheckStatus.Passed);
  }

  [Fact]
  public async Task WarningsModule_CheckHelperCompilesWithoutDiagnostics() {
    var result = await Run("Check.Equal(1, 1);", "22_warnings/check.cs");

    result.Diagnostics.Should().BeEmpty();
    result.Status.Should().Be(CheckStatus.Passed);
  }
}
