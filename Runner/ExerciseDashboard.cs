using System.Globalization;
using Runner.Resources;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Runner;

internal sealed class ExerciseDashboard(IAnsiConsole console) {
  public IRenderable Progress(RunnerOptions options) {
    var current  = options.CurrentIndex;
    var total    = options.Exercises.Length;
    var label = string.Format(Strings.Progress, "", "", current, total);
    var width    = Math.Max(0, console.Profile.Width - Markup.Remove(label).Length - 1);
    var complete = width * current / total;
    return new Markup(string.Format(Strings.Progress, new string('#', complete),
                                    new string('-', width - complete), current, total));
  }

  public string Commands(DashboardView view, bool passed) =>
    (view == DashboardView.Result ? "" : Strings.BackCommand) +
    (view == DashboardView.Hint ? "" : Strings.HintCommand)   +
    (passed ? Strings.NextCommand : "")                       + Strings.Menu;

  public IRenderable Frame(RunnerOptions options, IRenderable body) {
    var path   = options.Exercises[options.CurrentIndex].Path;
    var folder = Path.GetDirectoryName(path)?.Split('_', 2);
    var number = string.Format(Strings.ExerciseNumber, options.CurrentIndex + 1, options.Exercises.Length);
    var chapter = folder is [var id, var name]
      ? string.Format(Strings.CourseChapter, id,
                      CultureInfo.CurrentCulture.TextInfo.ToTitleCase(name.Replace('_', ' ')))
      : "";
    var heading = new Rule($"[bold]{Strings.Header}[/]").Centered().RuleStyle("grey");

    // When rendering blank lines for readability
    // new Text("") will use the console font size, whereas
    // Text.NewLine uses a larger fixed size, which looks janky
    return new Rows(heading,
                    new Text(""),
                    new Markup(chapter.Length == 0 ? number : $"[bold cyan]{Markup.Escape(chapter)}[/]  ·  {number}"),
                    Progress(options),
                    new Markup(string.Format(Strings.CurrentExercise, Markup.Escape(path))),
                    new Text(""),
                    body);
  }

  public string CourseLine(RunnerOptions options, int index) {
    var marker = index < options.CurrentIndex ? "✔" : index == options.CurrentIndex ? ">" : " ";
    return $"[{marker}] {options.Exercises[index].Path}";
  }

  public (IRenderable Frame, int First) ExerciseList(RunnerOptions options, int first, CourseMove move) {
    var commands = new Markup(Strings.CourseNavigation + Strings.CourseBack);
    var height   = BodyHeight(options, commands);
    var count    = options.Exercises.Length;
    first = move switch {
      CourseMove.Open     => options.CurrentIndex / height * height,
      CourseMove.Up       => first - 1,
      CourseMove.Down     => first + 1,
      CourseMove.PageUp   => first - height,
      CourseMove.PageDown => first + height,
      CourseMove.Home     => 0,
      CourseMove.End      => count - height,
      _                   => first
    };
    first = Math.Clamp(first, 0, Math.Max(0, count - height));
    var end  = Math.Min(first + height, count);
    var rows = new List<IRenderable>();
    for (var i = first; i < end; i++) {
      var style = i == options.CurrentIndex ? new Style(Color.Yellow, decoration: Decoration.Bold)
        : i         < options.CurrentIndex  ? new Style(Color.Green) : Style.Plain;
      rows.Add(new Text(CourseLine(options, i), style) { Overflow = Overflow.Ellipsis });
    }

    var title = $"{Strings.CourseTitle}   {first + 1}–{end} / {count}";
    var panel = new Panel(new Rows(rows)).Header($"[bold]{title}[/]").RoundedBorder().BorderColor(Color.Cyan1).Expand();
    return (Frame(options, new Rows(panel, commands)), first);
  }

  private int BodyHeight(RunnerOptions options, IRenderable footer) {
    // Measure only this frame. Console render hooks would also include the previous live screen.
    var settings = RenderOptions.Create(console, console.Profile.Capabilities);
    var frame= Frame(options, footer);
    var reserved = Segment.SplitLines(frame.Render(settings, console.Profile.Width)).Count + 4;
    return Math.Max(1, console.Profile.Height                                                - reserved);
  }

  public (IRenderable Frame, int Page) Render(RunnerOptions options, CheckResult result, DashboardView view,
                                              IRenderable   content, int         page,   string?       notice) {
    var title = view switch {
      DashboardView.Hint => Strings.HintHeading,
      _ => result.Status switch {
        CheckStatus.CompilationFailed => Strings.CompileError,
        CheckStatus.OutputMismatch    => Strings.Mismatch,
        CheckStatus.RuntimeError      => string.Format(Strings.RuntimeError, result.ExitCode),
        CheckStatus.LimitExceeded     => Strings.LimitTitle,
        CheckStatus.MissingFile       => Strings.MissingTitle,
        _                             => Strings.OutputTitle
      }
    };
    var color    = view != DashboardView.Result ? Color.Cyan1 : result.Passed ? Color.Green : Color.Maroon;
    var commands = new Markup(Commands(view, result.Passed));
    
    IRenderable status = notice != null
      ? new Text(notice)
      : new Markup((result.Passed ? Strings.PassedMessage : Strings.RetryMessage) +
                   $"  [Green1]●[/] {Strings.Watching}");

    // Wrap before paging so long compiler messages and output remain accessible.
    var width      = Math.Max(1, console.Profile.Width - 4);
    var renderOptions = RenderOptions.Create(console, console.Profile.Capabilities);
    var segments = content.Render(renderOptions, width);
    var lines = Segment.SplitLines(segments).ToArray();
    var height      = BodyHeight(options, new Rows(status, commands));
    var starts         = new List<int> { 0 };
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
    var body                    = new Paragraph();
    var first                   = starts[page];
    var end                     = page + 1 < starts.Count ? starts[page + 1] : lines.Length;
    for (var i = first; i < end; i++) {
      if (i > first) body.Append("\n");
      foreach (var segment in lines[i]) body.Append(segment.Text, segment.Style);
    }

    var panel = new Panel(body).Header($" [bold]{title}[/] ").RoundedBorder().BorderColor(color).Expand();
    return (Frame(options, new Rows(panel, status, commands)), page);
  }
}
