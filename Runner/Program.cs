using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Runner.Resources;
using Spectre.Console;
namespace Runner;

public sealed class SharplingRunner {
  private readonly IAnsiConsole        _console;
  private readonly TextWriter          _output;
  private readonly TextWriter          _error;
  private readonly Func<Task<string?>> _readKey;
  private readonly IChecker            _checker;
  private readonly string              _workingDirectory;
  private readonly string              _templatesDir;

  internal SharplingRunner(IAnsiConsole console, TextWriter error,            Func<Task<string?>> readKey,
                           IChecker     checker, string     workingDirectory, string              templatesDir) {
    _console          = console;
    _output           = console.Profile.Out.Writer;
    _error            = error;
    _readKey          = readKey;
    _checker          = checker;
    _workingDirectory = workingDirectory;
    _templatesDir     = templatesDir;
  }

  public static async Task<int> Main(string[] args) {
    Console.OutputEncoding = Encoding.UTF8;
    Console.InputEncoding  = Encoding.UTF8;

    var console = AnsiConsole.Console;
    var runner = new SharplingRunner(console, Console.Error, ReadKey, new Checker(console),
                                     Environment.CurrentDirectory, Path.Combine(AppContext.BaseDirectory, "course"));
    return await runner.Start(args);

    Task<string?> ReadKey() => Task.Run(() => Console.IsInputRedirected
                                          ? Console.ReadLine()
                                          : Console.ReadKey(true).KeyChar.ToString());
  }

  internal async Task<int> Start(string[] args) {
    try {
      return await Execute(args);
    }
    catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or Win32Exception) {
      await _error.WriteLineAsync(e.Message);
      return 2;
    }
  }

  private async Task<int> Execute(string[] args) {
    if (args is ["init"]) {
      return Initialize();
    }

    if (args is not ([] or ["watch"] or ["check"] or ["list"] or ["hint"] or ["run"] or ["reset"])) {
      await _output.WriteLineAsync(Strings.UsageHelp);
      return args is ["--help" or "-h"] ? 0 : 2;
    }

    // 
    //  Check that we have the course files to work with
    //
    var here = new DirectoryInfo(_workingDirectory);
    while (here != null && !File.Exists(Path.Combine(here.FullName, "sharplings.csproj"))
                        && !File.Exists(Path.Combine(here.FullName, "sharplings.slnx")))
      here = here.Parent;
    if (here == null) {
      await _error.WriteLineAsync(Strings.MissingCourseFilesError);
      return 2;
    }

    //
    //  Set up current sharplings progress
    //
    var root = File.Exists(Path.Combine(here.FullName, "sharplings.slnx"))
      ? Path.Combine(here.FullName, "sharplings")
      : here.FullName;
    var exercises = JsonSerializer.Deserialize<Exercise[]>(
                                                           await File.ReadAllTextAsync(
                                                            Path.Combine(_templatesDir, "course.json")))!;
    var stateDir = Path.Combine(root,     ".sharplings");
    var progress = Path.Combine(stateDir, "progress.txt");

    var completed = File.Exists(progress) ? (await File.ReadAllLinesAsync(progress)).ToList() : new List<string>();

    var options = new RunnerOptions(args, 0, exercises, root, completed, stateDir, progress);
    options.CurrentIndex = Current(options);

    switch (args) {
      case ["list"]:
        ListCourse(exercises, options.CurrentIndex);
        return 0;
      case ["check"]:
        return await PerformCheck(exercises, root);
    }

    //
    //  Ensure all of the exercises exist
    //
    foreach (var item in exercises) {
      var original = Starter(item, stateDir);
      if (File.Exists(original)) continue;
      Directory.CreateDirectory(Path.GetDirectoryName(original)!);
      File.Copy(Path.Combine(_templatesDir, item.Path), original);
    }

    return await Run(options);
  }

  private async Task<int> PerformCheck(Exercise[] exercises, string root) {
    foreach (var item in exercises) {
      _output.WriteLine(item.Path);
      var file = FileFor(item, root);
      if (!File.Exists(file) || !await _checker.Compile(item, file, await File.ReadAllTextAsync(file)))
        return 1;
    }

    _output.WriteLine(Strings.AllExercisesPassed, exercises.Length);
    return 0;
  }

  private string Stamp(Exercise e, string text) =>
    e.Path + " " + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

  private int Current(RunnerOptions options) {
    var i = 0;
    while (i < Math.Min(options.Completed.Count, options.Exercises.Length) &&
           File.Exists(FileFor(options.Exercises[i], options.RootPath))
        && options.Completed[i] == Stamp(options.Exercises[i],
                                         File.ReadAllText(FileFor(options.Exercises[i], options.RootPath)))) i++;
    options.Completed.RemoveRange(i, options.Completed.Count - i);
    return i;
  }

  private string Starter(Exercise e, string stateDir) => 
    Path.Combine(stateDir, "original", e.Path + ".txt");

  private void ListCourse(Exercise[] exercises, int currentIndex) {
    const string checkMark     = "[Green3][[\u2714]]";
    const string currentMarker = "[Yellow1][[>]]";
    const string incomplete    = "[White][[ ]]";

    for (var i = 0; i < exercises.Length; i++) {
      _console.MarkupLine("{0} {1}[/]",
                          (i  < currentIndex  ? checkMark :
                            i == currentIndex ? currentMarker :
                                                incomplete),
                          exercises[i].Path);
    }
  }

  private string FileFor(Exercise e, string root) =>
    Path.GetFullPath(e.Path, root);

  private void ShowProgressAndMenu(RunnerOptions options, bool passed, bool showHintCommand) {
    var current = options.CurrentIndex;
    var total = options.Exercises.Length;
    var label = string.Format(Strings.Progress, "", "", current, total);
    var width = Math.Max(0, _console.Profile.Width - Markup.Remove(label).Length - 1);
    var complete = width * current / total;
    _console.MarkupLine(Strings.Progress, new string('#', complete), new string('-', width - complete), current, total);
    _console.MarkupLine(Strings.CurrentExercise, Markup.Escape(options.Exercises[current].Path));
    _console.WriteLine();

    if (showHintCommand) _console.Markup(Strings.HintCommand);
    if (passed) _console.Markup(Strings.NextCommand);
    _console.Markup(Strings.Menu);
  }

  private async Task<int> Run(RunnerOptions options) {
    _console.MarkupLine(Strings.Header + Environment.NewLine);

    Task<string?>? input = null;
    while (options.CurrentIndex < options.Exercises.Length) {
      var item = options.Exercises[options.CurrentIndex];
      if (options.Args is ["hint"]) {
        await _output.WriteLineAsync(item.Hint);
        return 0;
      }

      var path = FileFor(item, options.RootPath);

      var source = Read();
      var passed = false;
      if (options.Args is not ["reset"]) {
        if (source == null) await _output.WriteLineAsync(Strings.MissingExerciseMessage);
        else passed = await _checker.Compile(item, path, source);
        if (options.Args is ["run"]) return passed ? 0 : 1;
        if (source != Read()) continue;
        _console.MarkupLine(passed ? Strings.PassedMessage : Strings.RetryMessage);
        _console.WriteLine();
      }

      ShowProgressAndMenu(options, passed, showHintCommand: true);

      while (true) {
        string? key;
        if (options.Args is ["reset"]) {
          key = "r";
        }
        else {
          var pending = PendingKey();
          await Task.WhenAny(pending, Task.Delay(200));
          if (source != Read()) {
            await Task.Delay(100); // Let atomic editor saves settle.
            break;
          }

          if (!pending.IsCompleted) continue;
          key = await ReadCommand();
        }

        switch (key) {
          case null or "q":
            return 0;
          case "h":
            if (_console.Profile.Capabilities.Interactive) _console.Clear();
            else _console.WriteLine();

            _console.MarkupLine(Strings.HintHeading);
            _console.WriteLine(item.Hint);
            _console.WriteLine();
            ShowProgressAndMenu(options, passed, showHintCommand: false);
            continue;
          case "l":
            await _output.WriteLineAsync();
            ListCourse(options.Exercises, options.CurrentIndex);
            ShowProgressAndMenu(options, passed, showHintCommand: true);
            continue;
          case "r":
            _output.WriteLine(Strings.DiscardEdits, item.Path);
            if (await ReadCommand() is "y" or "yes") {
              Directory.CreateDirectory(Path.GetDirectoryName(path)!);
              File.Copy(Starter(item, options.StateDir), path, true);
            }

            if (options.Args is ["reset"]) return 0;
            break;
          case "n":
            if (!passed || source == null) {
              await _output.WriteLineAsync(Strings.FixExerciseMessage);
              continue;
            }

            options.Completed.Add(Stamp(item, source));
            options.CurrentIndex = Current(options);
            await File.WriteAllLinesAsync(options.Progress + ".tmp", options.Completed);
            File.Move(options.Progress + ".tmp", options.Progress, true);
            break;
          default:
            continue;
        }

        break;
      }

      continue;

      string? Read() {
        return File.Exists(path) ? File.ReadAllText(path) : null;
      }
    }

    _output.WriteLine(Strings.CompleteCongratulations, options.CurrentIndex, options.Exercises.Length);
    return 0;

    async Task<string?> ReadCommand() {
      var value = await PendingKey();
      input = null;
      return value?.Trim().ToLowerInvariant();
    }

    Task<string?> PendingKey() {
      return input ??= _readKey();
    }
  }

  private int Initialize() {
    var destination = Path.Combine(_workingDirectory, "sharplings");
    if (Directory.Exists(destination)) {
      _error.WriteLine(Strings.AlreadyExists, destination);
      return 2;
    }

    foreach (var file in Directory.EnumerateFiles(_templatesDir, "*", SearchOption.AllDirectories)) {
      var target = Path.Combine(destination, Path.GetRelativePath(_templatesDir, file));
      Directory.CreateDirectory(Path.GetDirectoryName(target)!);
      File.Copy(file, target);
    }

    File.WriteAllText(Path.Combine(destination, ".gitignore"), ".sharplings/\nbin/\nobj/\n");
    _console.MarkupLine(Strings.GetStarted, destination);
    return 0;
  }
}
