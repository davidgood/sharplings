using System.Globalization;
using System.Text;
using Runner.Resources;
using Spectre.Console;

namespace Runner;

internal sealed class DiagnosticRenderer {
  public IEnumerable<(string Text, Style Style)> Lines(ExerciseDiagnostic[] diagnostics, string? path, int width) {
    var explained = new HashSet<string>();
    foreach (var diagnostic in diagnostics) {
      var source = diagnostic.Source;
      var severity = diagnostic.IsError ? Strings.ErrorLabel : Strings.WarningLabel;
      var accent = new Style(diagnostic.IsError ? Color.Red1 : Color.Yellow, decoration: Decoration.Bold);
      var location = source == null ? "" : $"({source.Line},{source.Column})";
      var prefix = path == null ? location : $"{path}{location}:";
      yield return ($"{prefix} {severity} {diagnostic.Id}: {diagnostic.Message}".TrimStart(), accent);

      if (source != null) {
        foreach (var line in Excerpt(source, width, accent)) yield return line;
      }

      if (explained.Add(diagnostic.Id) &&
          Strings.ResourceManager.GetString("Explain_" + diagnostic.Id, Strings.Culture) is { } guidance) {
        yield return (Strings.Guidance, new Style(Color.Cyan1, decoration: Decoration.Bold));
        yield return (guidance, Style.Plain);
      }
      yield return ("", Style.Plain);
    }
  }

  private IEnumerable<(string Text, Style Style)> Excerpt(SourceExcerpt source, int width, Style accent) {
    var digits = (source.Line + 1).ToString().Length;
    var available = Math.Max(8, width - digits - 5);
    var start = source.Column - 1;
    var prefix = Expand(source.Text[..start]).GetCellWidth();
    var length = Math.Max(1, Expand(source.Text.Substring(start, source.Length)).GetCellWidth());
    var offset = prefix + length >= available - 1 ? Math.Max(0, prefix - available / 3) : 0;

    string Line(int number, string text, string marker) =>
      $"{marker} {number.ToString().PadLeft(digits)} | {Window(Expand(text), offset, available)}";

    if (!string.IsNullOrWhiteSpace(source.Before))
      yield return (Line(source.Line - 1, source.Before, " "), Style.Plain);

    yield return (Line(source.Line, source.Text, ">"), new Style(decoration: Decoration.Bold));
    var indent = prefix - offset + (offset > 0 ? 1 : 0);
    var carets = Math.Min(length, available - indent - 1);
    yield return (new string(' ', digits + 3) + "| " + new string(' ', indent) + new string('^', carets), accent);

    if (!string.IsNullOrWhiteSpace(source.After))
      yield return (Line(source.Line + 1, source.After, " "), Style.Plain);
  }

  private string Expand(string text) => text.Replace("\t", "    ");

  // Clip all three lines at the same display column, keeping the diagnostic in view.
  private string Window(string text, int offset, int width) {
    if (offset == 0 && text.GetCellWidth() <= width) return text;
    var result = new StringBuilder();
    if (offset > 0) result.Append('…');
    var end = offset + width - result.Length - 1;
    var column = 0;
    var elements = StringInfo.GetTextElementEnumerator(text);
    while (elements.MoveNext()) {
      var element = elements.GetTextElement();
      column += element.GetCellWidth();
      if (column <= offset) continue;
      if (column > end) return result.Append('…').ToString();
      if (column - element.GetCellWidth() < offset) element = new string(' ', column - offset);
      result.Append(element);
    }
    return result.ToString();
  }
}
