using System.Globalization;
using Runner.Resources;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Runner;

internal sealed class ExerciseDashboard(IAnsiConsole console) {
  public IRenderable Progress(RunnerOptions options) {
    var current = options.CurrentIndex;
    var total = options.Exercises.Length;
    var label = string.Format(Strings.Progress, "", "", current, total);
    var width = Math.Max(0, console.Profile.Width - Markup.Remove(label).Length - 1);
    var complete = width * current / total;
    return new Markup(string.Format(Strings.Progress, new string('#', complete),
                                    new string('-', width - complete), current, total));
  }

  public string Commands(DashboardView view, bool passed) =>
    (view == DashboardView.Result ? "" : Strings.BackCommand) +
    (view == DashboardView.Hint ? "" : Strings.HintCommand) +
    (passed ? Strings.NextCommand : "") + Strings.Menu;

  public IRenderable Frame(RunnerOptions options, IRenderable body) {
    var path = options.Exercises[options.CurrentIndex].Path;
    var folder = Path.GetDirectoryName(path)?.Split('_', 2);
    var number = string.Format(Strings.ExerciseNumber, options.CurrentIndex + 1, options.Exercises.Length);
    var chapter = folder is [var id, var name]
      ? string.Format(Strings.CourseChapter, id, CultureInfo.CurrentCulture.TextInfo.ToTitleCase(name.Replace('_', ' '))) : "";
    var heading = new Rule($"[bold]{Strings.Header}[/]").LeftJustified().RuleStyle("grey");
    return new Rows(heading,
      new Markup(chapter.Length == 0 ? number : $"[bold cyan]{Markup.Escape(chapter)}[/]  ·  {number}"),
      Progress(options),
      new Markup(string.Format(Strings.CurrentExercise, Markup.Escape(path))),
      body);
  }

  public (IRenderable Frame, int Page) Render(RunnerOptions options, CheckResult result, DashboardView view,
                                              IRenderable content, int page, string? notice) {
    var title = view switch {
      DashboardView.Course => Strings.CourseTitle,
      DashboardView.Hint => Strings.HintHeading,
      _ => result.Status switch {
        CheckStatus.CompilationFailed => Strings.CompileError,
        CheckStatus.OutputMismatch => Strings.Mismatch,
        CheckStatus.RuntimeError => string.Format(Strings.RuntimeError, result.ExitCode),
        CheckStatus.LimitExceeded => Strings.LimitTitle,
        CheckStatus.MissingFile => Strings.MissingTitle,
        _ => Strings.OutputTitle
      }
    };
    var color = view != DashboardView.Result ? Color.Cyan1 : result.Passed ? Color.Green : Color.Red1;
    var commands = new Markup(Commands(view, result.Passed));
    IRenderable status = notice != null ? new Text(notice) :
      new Markup((result.Passed ? Strings.PassedMessage : Strings.RetryMessage) + $"  [cyan]●[/] {Strings.Watching}");

    // Wrap before paging so long compiler messages and output remain accessible.
    var width = Math.Max(1, console.Profile.Width - 4);
    var renderOptions = RenderOptions.Create(console, console.Profile.Capabilities);
    var segments = content.Render(renderOptions, width);
    var lines = Segment.SplitLines(segments).ToArray();
    var frame = Frame(options, new Rows(status, commands));
    // Measure only this frame. Console render hooks would also include the previous live screen.
    var reserved = Segment.SplitLines(frame.Render(renderOptions, console.Profile.Width)).Count() + 4;
    var height = Math.Max(1, console.Profile.Height - reserved);
    var starts = new List<int> { 0 };
    var hasDiagnostics = view == DashboardView.Result && result.Diagnostics.Length > 0;
    while (starts[^1] + height < lines.Length) {
      var next = starts[^1] + height;
      if (hasDiagnostics) {
        // Prefer the blank line between diagnostics to splitting an excerpt from its guidance.
        for (var i = next - 1; i > starts[^1]; i--) {
          if (lines[i].Any(segment => segment.Text.Length > 0)) continue;
          next = i + 1;
          break;
        }
      }
      starts.Add(next);
    }
    page = Math.Clamp(page, 0, starts.Count - 1);
    if (starts.Count > 1) title += "   " + string.Format(Strings.PageLabel, page + 1, starts.Count);
    var body = new Paragraph();
    var first = starts[page];
    var end = page + 1 < starts.Count ? starts[page + 1] : lines.Length;
    for (var i = first; i < end; i++) {
      if (i > first) body.Append("\n");
      foreach (var segment in lines[i]) body.Append(segment.Text, segment.Style);
    }
    var panel = new Panel(body).Header($" [bold]{title}[/] ").RoundedBorder().BorderColor(color).Expand();
    return (Frame(options, new Rows(panel, status, commands)), page);
  }
}
