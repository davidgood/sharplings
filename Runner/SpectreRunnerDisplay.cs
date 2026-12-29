using Runner.Resources;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Runner;

internal enum DashboardView { Result, Hint, Course }

internal enum CourseMove { Open, Refresh, Up, Down, PageUp, PageDown, Home, End }

internal interface IRunnerDisplay {
  bool Resized { get; }
  Task<int> Watch(Func<Task<int>> run);
  void Checking(RunnerOptions options);
  int Show(RunnerOptions options, CheckResult result, DashboardView view, int page, string? notice = null);
  void ConfirmReset(RunnerOptions options);
  void Complete(int count);
  void ListCourse(RunnerOptions options);
  void ShowCourse(RunnerOptions options, CourseMove move);
  void PrintResult(Exercise item, CheckResult result);
  void Initialized(string destination);
  void Message(string message);
}

internal sealed class SpectreRunnerDisplay(IAnsiConsole console) : IRunnerDisplay {
  private readonly TextWriter              _output      = console.Profile.Out.Writer;
  private readonly DiagnosticRenderer      _diagnostics = new();
  private readonly ExerciseDashboard       _dashboard   = new(console);
  private          int                     _firstExercise;
  private          LiveDisplayContext?     _live;
  private          (int Width, int Height) _size;

  public bool Resized => _live != null && _size != (console.Profile.Width, console.Profile.Height);

  public async Task<int> Watch(Func<Task<int>> run) {
    if (!console.Profile.Capabilities.Interactive || console.Profile.Width < 40 || console.Profile.Height < 12) {
      console.MarkupLine(Strings.Header);
      return await run();
    }

    return await console.Live(new Markup(Strings.Header)).StartAsync(async context => {
      _live = context;
      try {
        return await run();
      }
      finally {
        _live = null;
      }
    });
  }

  public void Checking(RunnerOptions options) {
    _live?.UpdateTarget(_dashboard.Frame(options, new Text(Strings.Checking)));
  }

  public int Show(RunnerOptions options, CheckResult result, DashboardView view, int page, string? notice = null) {
    var item = options.Exercises[options.CurrentIndex];
    if (_live != null) {
      _size = (console.Profile.Width, console.Profile.Height);
      var content = view == DashboardView.Hint ? item.Hint : DescribeOutput(result);
      var body = new Paragraph();
      if (view == DashboardView.Result) {
        var separator = "";
        foreach (var (text, style) in _diagnostics.Lines(result.Diagnostics, null, console.Profile.Width - 4)) {
          if (text.Length == 0) {
            separator = "\n\n";
            continue;
          }

          body.Append(separator + text, style);
          separator = "\n";
        }

        if (content.Length > 0) body.Append(separator);
        if (content.Length == 0 && result.Diagnostics.Length == 0) content = Strings.NoOutput;
      }

      body.Append(content);
      var (frame, selectedPage) = _dashboard.Render(options, result, view, body, page, notice);
      _live.UpdateTarget(frame);
      return selectedPage;
    }

    if (notice != null) {
      Message(notice);
      return 0;
    }

    switch (view) {
      case DashboardView.Hint:
        console.WriteLine();
        console.MarkupLine(Strings.HintHeading);
        console.WriteLine(item.Hint);
        console.WriteLine();
        break;
      default:
        PrintDiagnostics(item, result);
        var output = DescribeOutput(result);
        _output.Write(output);
        if (output.Length > 0 && !output.EndsWith('\n')) _output.WriteLine();
        console.MarkupLine(result.Passed ? Strings.PassedMessage : Strings.RetryMessage);
        console.WriteLine();
        break;
    }

    console.Write(_dashboard.Progress(options));
    console.WriteLine();
    console.MarkupLine(Strings.CurrentExercise, Markup.Escape(item.Path));
    console.WriteLine();
    console.Markup(_dashboard.Commands(view, result.Passed));
    return 0;
  }

  public void Message(string message) => _output.WriteLine(message);

  public void Initialized(string destination) => console.MarkupLine(Strings.GetStarted, Markup.Escape(destination));

  public void ConfirmReset(RunnerOptions options) {
    var prompt = string.Format(Strings.DiscardEdits, options.Exercises[options.CurrentIndex].Path);
    if (_live == null) Message(prompt);
    else _live.UpdateTarget(_dashboard.Frame(options, new Panel(new Text(prompt)).BorderColor(Color.Yellow)));
  }

  public void Complete(int count) {
    var message = string.Format(Strings.CompleteCongratulations, count, count);
    if (_live == null) Message(message);
    else _live.UpdateTarget(new Panel(new Text(message)).BorderColor(Color.Green).Expand());
  }

  public void ShowCourse(RunnerOptions options, CourseMove move) {
    if (_live == null) {
      if (move != CourseMove.Open) return;
      _output.WriteLine();
      ListCourse(options);
      console.Markup(Strings.CourseBack);
      return;
    }

    _size = (console.Profile.Width, console.Profile.Height);
    var (frame, first) = _dashboard.ExerciseList(options, _firstExercise, move);
    _firstExercise = first;
    _live.UpdateTarget(frame);
  }

  public void ListCourse(RunnerOptions options) {
    for (var i = 0; i < options.Exercises.Length; i++)
      Message(_dashboard.CourseLine(options, i));
  }

  public void PrintResult(Exercise item, CheckResult result) {
    PrintDiagnostics(item, result);
    _output.Write(DescribeOutput(result));
  }

  private void PrintDiagnostics(Exercise item, CheckResult result) {
    foreach (var (line, _) in _diagnostics.Lines(result.Diagnostics, item.Path, console.Profile.Width))
      Message(line);
  }

  private string DescribeOutput(CheckResult result) {
    var text = new System.Text.StringBuilder();
    text.Append(result.Output);
    if (result.StandardError.Length > 0) {
      if (text.Length > 0 && text[^1] != '\n') text.AppendLine();
      text.Append(result.StandardError);
    }

    var detail = result.Status switch {
      CheckStatus.OutputMismatch => string.Format(Strings.ExpectedOutput, result.Expected),
      CheckStatus.RuntimeError   => string.Format(Strings.RuntimeError,   result.ExitCode),
      CheckStatus.LimitExceeded  => Strings.TimeoutMessage,
      CheckStatus.MissingFile    => Strings.MissingExerciseMessage,
      _                          => null
    };
    if (detail != null) {
      if (text.Length > 0 && text[^1] != '\n') text.AppendLine();
      text.AppendLine(detail);
    }

    return _live == null ? text.ToString() : text.ToString().TrimEnd('\r', '\n');
  }
}
