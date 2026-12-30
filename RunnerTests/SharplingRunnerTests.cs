using FluentAssertions;
using Runner;
using Runner.Resources;
using Spectre.Console;

namespace RunnerTests;

public sealed class SharplingRunnerTests : IDisposable {
  private readonly DirectoryInfo   _root  = Directory.CreateTempSubdirectory("sharplings-tests-");
  private readonly StringWriter    _error = new();
  private readonly string          _templates;
  private readonly StringWriter    _output  = new();
  private readonly Queue<string>   _keys    = new();
  private readonly StubCompiler     _compiler = new();
  private readonly SharplingRunner _runner;

  public SharplingRunnerTests() {
    _templates = _root.CreateSubdirectory("course").FullName;
    File.WriteAllText(Path.Combine(_root.FullName, "sharplings.csproj"), "");
    File.WriteAllText(Path.Combine(_templates, "course.json"), """
                                                               [{"Path":"first.cs","Hint":"First hint","Expected":null},
                                                                {"Path":"second.cs","Hint":"Second hint","Expected":"hello"}]
                                                               """);
    foreach (var file in new[] { "first.cs", "second.cs" })
    {
      File.WriteAllText(Path.Combine(_templates,     file), "starter");
      File.WriteAllText(Path.Combine(_root.FullName, file), "edited");
    }

    _runner = CreateRunner(_root.FullName, ReadKey);
  }

  private SharplingRunner CreateRunner(string directory, Func<Task<string?>> readKey, bool interactive = false) {
    var console = AnsiConsole.Create(new AnsiConsoleSettings {
      Out         = new AnsiConsoleOutput(_output),
      // Keep CI detection from overriding the terminal mode under test.
      Enrichment  = { UseDefaultEnrichers = false },
      Ansi        = interactive ? AnsiSupport.Yes : AnsiSupport.No,
      Interactive = interactive ? InteractionSupport.Yes : InteractionSupport.No
    });
    console.Profile.Width  = 80;
    console.Profile.Height = 24;
    return new SharplingRunner(new SpectreRunnerDisplay(console), _error, readKey, _compiler, directory, _templates);
  }

  private Task<string?> ReadKey() =>
    Task.FromResult(_keys.TryDequeue(out var key) ? key : null);

  private string Progress => Path.Combine(_root.FullName, ".sharplings", "progress.txt");

  [Fact]
  public async Task Start_LiveViews_ReturnToResultWithoutRechecking() {
    var runner = CreateRunner(_root.FullName, ReadKey, interactive: true);
    foreach (var key in new[] { "h", "l", "b", "q" }) _keys.Enqueue(key);

    (await runner.Start(["watch"])).Should().Be(0);

    var text = _output.ToString();
    text.Should().Contain("Exercise 1 of 2").And.Contain("First hint").And.Contain("second.cs");
    text.LastIndexOf(Strings.OutputTitle, StringComparison.Ordinal).Should()
        .BeGreaterThan(text.LastIndexOf("second.cs", StringComparison.Ordinal));
    _compiler.Checked.Should().ContainSingle();
    File.Exists(Progress).Should().BeFalse();
  }

  [Fact]
  public async Task Start_LiveCourse_PagesThroughAllPaths() {
    var course = Enumerable.Range(1, 22).Select(i => new { Path = $"lesson{i}.cs", Hint = "" });
    File.WriteAllText(Path.Combine(_templates, "course.json"), System.Text.Json.JsonSerializer.Serialize(course));
    foreach (var item in course) File.WriteAllText(Path.Combine(_templates, item.Path), "");
    var runner = CreateRunner(_root.FullName, ReadKey, interactive: true);
    foreach (var key in new[] { "l", "-", "+", "+", "q" }) _keys.Enqueue(key);

    (await runner.Start([])).Should().Be(0);

    var text = _output.ToString();
    foreach (var item in course) text.Should().Contain(item.Path);
    text.Should().Contain(Strings.MissingExerciseMessage);
    _compiler.Checked.Should().BeEmpty();
  }

  [Fact]
  public async Task Start_CourseKeys_ScrollWithoutAdvancingAndEscapeReturnsToResults() {
    var course = Enumerable.Range(1, 50).Select(i => new { Path = $"lesson{i}.cs", Hint = "" });
    File.WriteAllText(Path.Combine(_templates, "course.json"), System.Text.Json.JsonSerializer.Serialize(course));
    foreach (var item in course) File.WriteAllText(Path.Combine(_templates, item.Path), "");
    File.WriteAllText(Path.Combine(_root.FullName, "lesson1.cs"), "edited");
    var screens = new List<string>();
    foreach (var key in new[] { "l", "DownArrow", "UpArrow", "PageDown", "PageUp", "End", "Home", "Escape", "q" })
      _keys.Enqueue(key);
    var runner = CreateRunner(_root.FullName, () => {
      screens.Add(_output.ToString());
      _output.GetStringBuilder().Clear();
      return ReadKey();
    }, interactive: true);

    (await runner.Start([])).Should().Be(0);

    screens[1].Should().Contain("PgUp/PgDn").And.Contain("Home/End").And.Contain("Esc");
    screens[2].Should().Contain("Course   2–").And.NotContain("[>] lesson1.cs");
    screens[3].Should().Contain("Course   1–");
    screens[4].Should().NotContain("Course   1–").And.NotContain("Course   2–");
    screens[5].Should().Contain("Course   1–");
    screens[6].Should().Contain("lesson50.cs");
    screens[7].Should().Contain("[>] lesson1.cs");
    screens[8].Should().Contain(Strings.OutputTitle);
    _compiler.Checked.Should().ContainSingle();
    File.Exists(Progress).Should().BeFalse();
  }

  [Theory]
  [InlineData(16)]
  [InlineData(17)]
  [InlineData(24)]
  public void Course_OpensOnCurrentExerciseAndClampsScrollingAtBothEnds(int height) {
    using var output = new StringWriter();
    var console = AnsiConsole.Create(new AnsiConsoleSettings {
      Out        = new AnsiConsoleOutput(output),
      Enrichment = { UseDefaultEnrichers = false },
      Ansi       = AnsiSupport.No
    });
    console.Profile.Width  = 80;
    console.Profile.Height = height;
    var dashboard = new ExerciseDashboard(console);
    var exercises = Enumerable.Range(1, 94).Select(i => new Exercise { Path = $"item{i}.cs", Hint = "" }).ToArray();
    var options   = new RunnerOptions([], 65, exercises, "", [], "", "");

    var (frame, first) = dashboard.ExerciseList(options, 0, CourseMove.Open);
    console.Write(frame);

    first.Should().BePositive();
    output.ToString().Should().Contain("[>] item66.cs");

    // The current exercise can occupy either edge of the opening page.
    output.GetStringBuilder().Clear();
    console.Write(dashboard.ExerciseList(options, first, CourseMove.Up).Frame);
    output.ToString().Should().Contain("[✔] item65.cs");

    output.GetStringBuilder().Clear();
    console.Write(dashboard.ExerciseList(options, first, CourseMove.Down).Frame);
    output.ToString().Should().Contain("[ ] item67.cs");

    var last = dashboard.ExerciseList(options, first, CourseMove.End).First;
    dashboard.ExerciseList(options, last, CourseMove.Down).First.Should().Be(last);
    dashboard.ExerciseList(options, last, CourseMove.PageDown).First.Should().Be(last);
    dashboard.ExerciseList(options, 0,    CourseMove.Up).First.Should().Be(0);
    dashboard.ExerciseList(options, 0,    CourseMove.PageUp).First.Should().Be(0);
  }

  [Fact]
  public async Task Start_RedirectedWatch_PrintsPlainTextWithoutLiveUpdates() {
    _keys.Enqueue("q");
    (await _runner.Start([])).Should().Be(0);

    _output.ToString().Should().Contain("first.cs").And.NotContain("\u001b").And.NotContain(Strings.Checking);
  }

  [Theory]
  [InlineData(true)]
  [InlineData(false)]
  public async Task Start_Hint_ShowsMultilineTextAndRestoresProgressAndCommands(bool passed) {
    File.WriteAllText(Path.Combine(_templates, "course.json"), """
                                                               [{"Path":"first.cs","Hint":"Use [index].\n\nTry again."}]
                                                               """);
    _compiler.Passes = passed;
    _keys.Enqueue("h");
    _keys.Enqueue("q");

    (await _runner.Start(["watch"])).Should().Be(0);

    var text     = _output.ToString().ReplaceLineEndings("\n");
    var sections = text.Split("Hint\n");
    sections.Should().HaveCount(2);
    var view = sections[1];
    view.Should().StartWith("Use [index].\n\nTry again.\n\nProgress: [>")
        .And.Contain("] 0/1\nCurrent Exercise: first.cs\n\n")
        .And.EndWith(Markup.Remove(Strings.Menu))
        .And.NotContain(Markup.Remove(Strings.HintCommand));
    var next = Markup.Remove(Strings.NextCommand);
    if (passed) view.Should().Contain(next);
    else view.Should().NotContain(next);
    _compiler.Checked.Should().ContainSingle();
    File.Exists(Progress).Should().BeFalse();
  }

  [Theory]
  [InlineData("h")]
  [InlineData("l")]
  [InlineData("x")]
  [InlineData("q")]
  public async Task Start_NonAdvanceCommand_DoesNotSaveProgress(string key) {
    _keys.Enqueue(key);
    _keys.Enqueue("q");

    (await _runner.Start(["watch"])).Should().Be(0);
    File.Exists(Progress).Should().BeFalse();
    _compiler.Checked.Should().ContainSingle();
  }

  [Fact]
  public async Task Start_NextAfterPass_SavesOnlyCurrentExercise() {
    _keys.Enqueue("n");
    _keys.Enqueue("q");

    (await _runner.Start([])).Should().Be(0);
    (await File.ReadAllLinesAsync(Progress)).Should().ContainSingle().Which.Should().StartWith("first.cs ");
    _compiler.Checked.Should().Equal("first.cs", "second.cs");
  }

  [Fact]
  public async Task Start_NextAfterFailure_DoesNotSaveProgress() {
    _compiler.Passes = false;
    _keys.Enqueue("n");
    _keys.Enqueue("q");

    (await _runner.Start([])).Should().Be(0);
    File.Exists(Progress).Should().BeFalse();
  }

  [Fact]
  public async Task Start_ConfirmedReset_RestoresAndRechecksCurrentExercise() {
    _keys.Enqueue("r");
    _keys.Enqueue("y");
    _keys.Enqueue("q");

    (await _runner.Start([])).Should().Be(0);
    (await File.ReadAllTextAsync(Path.Combine(_root.FullName, "first.cs"))).Should().Be("starter");
    _compiler.Checked.Should().Equal("first.cs", "first.cs");
    File.Exists(Progress).Should().BeFalse();
  }

  [Theory]
  [InlineData(true,  0)]
  [InlineData(false, 1)]
  public async Task Start_Run_ReturnsCheckerStatus(bool passes, int exitCode) {
    _compiler.Passes = passes;

    (await _runner.Start(["run"])).Should().Be(exitCode);
    File.Exists(Progress).Should().BeFalse();
  }

  [Theory]
  [InlineData("--help",  0)]
  [InlineData("-h",      0)]
  [InlineData("unknown", 2)]
  public async Task Start_HelpOrInvalidCommand_ShowsUsageWithoutCourse(string command, int code) {
    File.Delete(Path.Combine(_root.FullName, "sharplings.csproj"));

    (await _runner.Start([command])).Should().Be(code);
    _output.ToString().Should().Contain(Strings.UsageHelp);
    _compiler.Checked.Should().BeEmpty();
  }

  [Fact]
  public async Task Start_ExtraArguments_RejectsOtherwiseValidCommand() {
    (await _runner.Start(["run", "extra"])).Should().Be(2);
    _output.ToString().Should().Contain(Strings.UsageHelp);
    _compiler.Checked.Should().BeEmpty();
  }

  [Fact]
  public async Task Start_EditWhileWaiting_RechecksNewSourceBeforeApplyingPendingCommand() {
    var path  = Path.Combine(_root.FullName, "first.cs");
    var reads = 0;
    var watching = CreateRunner(_root.FullName, () => {
      if (++reads == 1) File.WriteAllText(path, "updated");
      return Task.FromResult<string?>(reads == 1 ? "n" : "q");
    });

    (await watching.Start(["watch"])).Should().Be(0);
    _compiler.Sources.Should().Equal("edited", "updated", "edited");
    _compiler.Checked.Should().Equal("first.cs", "first.cs", "second.cs");
    (await File.ReadAllLinesAsync(Progress)).Should().ContainSingle().Which.Should().StartWith("first.cs ");
  }

  [Theory]
  [InlineData(true)]
  [InlineData(false)]
  public async Task Start_FromNestedDirectory_ResolvesCourseRoot(bool solution) {
    var nested = _root.CreateSubdirectory("nested").CreateSubdirectory("child");
    if (solution)
    {
      File.Delete(Path.Combine(_root.FullName, "sharplings.csproj"));
      await File.WriteAllTextAsync(Path.Combine(_root.FullName, "sharplings.slnx"), "");
      var course = _root.CreateSubdirectory("sharplings");
      await File.WriteAllTextAsync(Path.Combine(course.FullName, "first.cs"), "solution source");
    }

    var nestedRunner = CreateRunner(nested.FullName, ReadKey);

    (await nestedRunner.Start(["run"])).Should().Be(0);
    _compiler.Sources.Should().ContainSingle().Which.Should().Be(solution ? "solution source" : "edited");
  }

  [Fact]
  public async Task Start_OutsideCourse_ReportsError() {
    File.Delete(Path.Combine(_root.FullName, "sharplings.csproj"));

    (await _runner.Start(["list"])).Should().Be(2);
    _error.ToString().Should().Contain(Strings.MissingCourseFilesError);
  }

  [Theory]
  [InlineData(null)]
  [InlineData("[")]
  [InlineData("[{}]")]
  public async Task Start_MissingOrMalformedCourse_ReportsErrorBeforeChecking(string? json) {
    var manifest = Path.Combine(_templates, "course.json");
    if (json is null) File.Delete(manifest);
    else await File.WriteAllTextAsync(manifest, json);

    (await _runner.Start(["check"])).Should().Be(2);
    _error.ToString().Should().NotBeEmpty();
    _compiler.Checked.Should().BeEmpty();
  }

  [Fact]
  public async Task Start_Init_CopiesNestedFilesAndCreatesIgnoreRules() {
    var folder = Directory.CreateDirectory(Path.Combine(_templates, "intro"));
    await File.WriteAllTextAsync(Path.Combine(folder.FullName, "lesson.cs"), "lesson");
    var destination = Path.Combine(_root.FullName, "sharplings");

    (await _runner.Start(["init"])).Should().Be(0);
    (await File.ReadAllTextAsync(Path.Combine(destination, "intro", "lesson.cs"))).Should().Be("lesson");
    (await File.ReadAllTextAsync(Path.Combine(destination, "course.json"))).Should()
                                                                           .Be(await File
                                                                                .ReadAllTextAsync(Path
                                                                                  .Combine(_templates,
                                                                                     "course.json")));
    (await File.ReadAllLinesAsync(Path.Combine(destination, ".gitignore"))).Should().Contain(".sharplings/");
  }

  [Fact]
  public async Task Start_InitExistingDirectory_PreservesStudentEdits() {
    var destination = _root.CreateSubdirectory("sharplings");
    var path        = Path.Combine(destination.FullName, "first.cs");
    await File.WriteAllTextAsync(path, "my work");

    (await _runner.Start(["init"])).Should().Be(2);
    (await File.ReadAllTextAsync(path)).Should().Be("my work");
    _error.ToString().Should().NotBeEmpty();
  }

  [Fact]
  public async Task Start_List_ShowsCourseWithoutCreatingState() {
    (await _runner.Start(["list"])).Should().Be(0);
    _output.ToString().Should().Contain("[>] first.cs");
    _output.ToString().Should().Contain("[ ] second.cs");
    _compiler.Checked.Should().BeEmpty();
    Directory.Exists(Path.GetDirectoryName(Progress)).Should().BeFalse();
  }

  [Fact]
  public async Task Start_Check_CompilesAllExercisesInOrderWithoutSavingProgress() {
    (await _runner.Start(["check"])).Should().Be(0);
    _compiler.Checked.Should().Equal("first.cs", "second.cs");
    _output.ToString().Should().Contain(string.Format(Strings.AllExercisesPassed, 2));
    File.Exists(Progress).Should().BeFalse();
  }

  [Fact]
  public async Task Start_CheckFailure_StopsAtFirstFailure() {
    _compiler.Passes = false;

    (await _runner.Start(["check"])).Should().Be(1);
    _compiler.Checked.Should().ContainSingle().Which.Should().Be("first.cs");
    _output.ToString().Should().NotContain("second.cs");
  }

  [Theory]
  [InlineData("check")]
  [InlineData("run")]
  public async Task Start_MissingSource_FailsWithoutCompiling(string command) {
    File.Delete(Path.Combine(_root.FullName, "first.cs"));

    (await _runner.Start([command])).Should().Be(1);
    _compiler.Checked.Should().BeEmpty();
    File.Exists(Progress).Should().BeFalse();
  }

  [Theory]
  [InlineData(" YES ", "starter")]
  [InlineData("n",     "edited")]
  [InlineData("",      "edited")]
  [InlineData(null,    "edited")]
  public async Task Start_Reset_OnlyRestoresOnConfirmation(string? response, string expected) {
    if (response != null) _keys.Enqueue(response);

    (await _runner.Start(["reset"])).Should().Be(0);
    (await File.ReadAllTextAsync(Path.Combine(_root.FullName, "first.cs"))).Should().Be(expected);
    _compiler.Checked.Should().BeEmpty();
    File.Exists(Progress).Should().BeFalse();
  }

  [Fact]
  public async Task Start_ResetDeletedSource_UsesOriginalSnapshot() {
    (await _runner.Start(["hint"])).Should().Be(0);
    await File.WriteAllTextAsync(Path.Combine(_templates, "first.cs"), "changed template");
    var path = Path.Combine(_root.FullName, "first.cs");
    File.Delete(path);
    _keys.Enqueue("y");

    (await _runner.Start(["reset"])).Should().Be(0);
    (await File.ReadAllTextAsync(path)).Should().Be("starter");
  }

  [Fact]
  public async Task Start_EndOfInput_ExitsWithoutClaimingCompletion() {
    (await _runner.Start(["watch"])).Should().Be(0);
    _compiler.Checked.Should().ContainSingle();
    File.Exists(Progress).Should().BeFalse();
    _output.ToString().Should().NotContain(string.Format(Strings.CompleteCongratulations, 2, 2));
  }

  [Fact]
  public async Task Start_Resume_HintAndListReflectSavedProgress() {
    _keys.Enqueue(" N ");
    _keys.Enqueue("q");
    (await _runner.Start([])).Should().Be(0);
    _output.GetStringBuilder().Clear();
    _compiler.Checked.Clear();

    (await _runner.Start(["hint"])).Should().Be(0);
    _output.ToString().Should().Contain("Second hint");
    (await _runner.Start(["list"])).Should().Be(0);
    _output.ToString().Should().Contain("[✔] first.cs");
    _output.ToString().Should().Contain("[>] second.cs");
    _compiler.Checked.Should().BeEmpty();
  }

  [Fact]
  public async Task Start_CompletedCourse_ResumesWithoutRechecking() {
    _keys.Enqueue("n");
    _keys.Enqueue("n");
    (await _runner.Start([])).Should().Be(0);
    (await File.ReadAllLinesAsync(Progress)).Should().HaveCount(2);
    File.Exists(Progress + ".tmp").Should().BeFalse();
    _output.GetStringBuilder().Clear();
    _compiler.Checked.Clear();

    (await _runner.Start([])).Should().Be(0);
    _output.ToString().Should().Contain(string.Format(Strings.CompleteCongratulations, 2, 2));
    _compiler.Checked.Should().BeEmpty();
  }

  [Fact]
  public async Task Start_EarlierExerciseEdited_DropsStaleCompletionsOnNextSave() {
    _keys.Enqueue("n");
    _keys.Enqueue("n");
    (await _runner.Start([])).Should().Be(0);
    var oldStamp = (await File.ReadAllLinesAsync(Progress))[0];
    await File.WriteAllTextAsync(Path.Combine(_root.FullName, "first.cs"), "revised");
    _compiler.Checked.Clear();
    _keys.Enqueue("n");
    _keys.Enqueue("q");

    (await _runner.Start([])).Should().Be(0);
    _compiler.Checked.Should().Equal("first.cs", "second.cs");
    (await File.ReadAllLinesAsync(Progress)).Should().ContainSingle().Which.Should().NotBe(oldStamp);
  }

  [Fact]
  public async Task Start_EmptyCourse_CompletesWithoutReadingInput() {
    await File.WriteAllTextAsync(Path.Combine(_templates, "course.json"), "[]");
    _keys.Enqueue("q");

    (await _runner.Start([])).Should().Be(0);
    _compiler.Checked.Should().BeEmpty();
    _keys.Should().ContainSingle();
    _output.ToString().Should().Contain(string.Format(Strings.CompleteCongratulations, 0, 0));
  }

  public void Dispose() {
    _error.Dispose();
    _output.Dispose();
    _root.Delete(true);
  }

  private sealed class StubCompiler : ICompiler {
    public bool         Passes  { get; set; } = true;
    public List<string> Checked { get; }      = [];
    public List<string> Sources { get; }      = [];

    public Task<CheckResult> Compile(Exercise exercise, string path, string source) {
      Checked.Add(exercise.Path);
      Sources.Add(source);
      return Task.FromResult(new CheckResult(Passes ? CheckStatus.Passed : CheckStatus.CompilationFailed));
    }
  }
}
