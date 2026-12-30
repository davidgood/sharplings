using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Runner.Resources;
using Spectre.Console;

namespace Runner;

public sealed class SharplingRunner {
  private readonly IRunnerDisplay      _display;
  private readonly TextWriter          _error;
  private readonly Func<Task<string?>> _readKey;
  private readonly ICompiler            _compiler;
  private readonly string              _workingDirectory;
  private readonly string              _templatesDir;

  internal SharplingRunner(IRunnerDisplay display, TextWriter error, Func<Task<string?>> readKey,
                           ICompiler compiler, string workingDirectory, string templatesDir) {
    _display          = display;
    _error            = error;
    _readKey          = readKey;
    _compiler          = compiler;
    _workingDirectory = workingDirectory;
    _templatesDir     = templatesDir;
  }

  public static async Task<int> Main(string[] args) {
    Console.OutputEncoding = Encoding.UTF8;
    Console.InputEncoding  = Encoding.UTF8;

    var console = AnsiConsole.Console;
    var display = new SpectreRunnerDisplay(console);
    var runner = new SharplingRunner(display, Console.Error, ReadKey, new Compiler(),
                                     Environment.CurrentDirectory, Path.Combine(AppContext.BaseDirectory, "course"));
    return await runner.Start(args);

    Task<string?> ReadKey() => Task.Run(() => {
      if (Console.IsInputRedirected) return Console.ReadLine();
      var key = Console.ReadKey(intercept: true);
      return key.Key switch {
        ConsoleKey.UpArrow or ConsoleKey.DownArrow or ConsoleKey.PageUp or ConsoleKey.PageDown
          or ConsoleKey.Home or ConsoleKey.End or ConsoleKey.Escape => key.Key.ToString(),
        _ => key.KeyChar.ToString()
      };
    });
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
      _display.Message(Strings.UsageHelp);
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
        _display.ListCourse(options);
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

    if (args is ["hint"] && options.CurrentIndex < exercises.Length) {
      _display.Message(exercises[options.CurrentIndex].Hint);
      return 0;
    }

    if (args is ["run"] or ["reset"]) return await Run(options);
    return await _display.Watch(() => Run(options));
  }

  private async Task<int> PerformCheck(Exercise[] exercises, string root) {
    foreach (var item in exercises) {
      _display.Message(item.Path);
      var file = FileFor(item, root);
      var result = File.Exists(file)
        ? await _compiler.Compile(item, file, await File.ReadAllTextAsync(file))
        : new CheckResult(CheckStatus.MissingFile);
      _display.PrintResult(item, result);
      if (!result.Passed) return 1;
    }

    _display.Message(string.Format(Strings.AllExercisesPassed, exercises.Length));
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

  private string FileFor(Exercise e, string root) =>
    Path.GetFullPath(e.Path, root);

  private async Task<int> Run(RunnerOptions options) {
    Task<string?>? input = null;
    while (options.CurrentIndex < options.Exercises.Length) {
      var item = options.Exercises[options.CurrentIndex];
      var path = FileFor(item, options.RootPath);
      var source = Read();

      if (options.Args is ["reset"]) {
        await Reset();
        return 0;
      }

      if (options.Args is not ["run"]) _display.Checking(options);
      var result = source == null
        ? new CheckResult(CheckStatus.MissingFile)
        : await _compiler.Compile(item, path, source);

      if (options.Args is ["run"]) {
        _display.PrintResult(item, result);
        return result.Passed ? 0 : 1;
      }
      if (source != Read()) continue;

      var view = DashboardView.Result;
      var page = 0;
      _display.Show(options, result, view, page);

      async Task Reset() {
        _display.ConfirmReset(options);
        if (await ReadCommand() is "y" or "yes") {
          Directory.CreateDirectory(Path.GetDirectoryName(path)!);
          File.Copy(Starter(item, options.StateDir), path, true);
        }
      }

      while (true) {
        var pending = PendingKey();
        await Task.WhenAny(pending, Task.Delay(200));
        if (source != Read()) {
          await Task.Delay(100); // Let atomic editor saves settle.
          break;
        }

        if (!pending.IsCompleted) {
          if (_display.Resized) {
            if (view == DashboardView.Course) _display.ShowCourse(options, CourseMove.Refresh);
            else page = _display.Show(options, result, view, page);
          }
          continue;
        }

        var key = await ReadCommand();
        switch (key) {
          case null or "q":
            return 0;
          case "l":
            view = DashboardView.Course;
            _display.ShowCourse(options, CourseMove.Open);
            continue;
          case "h" or "b" or "escape":
            view = key == "h" ? DashboardView.Hint : DashboardView.Result;
            page = _display.Show(options, result, view, 0);
            continue;
          case var _ when view == DashboardView.Course:
            var move = key switch {
              "uparrow" => CourseMove.Up,
              "downarrow" => CourseMove.Down,
              "pageup" or "-" => CourseMove.PageUp,
              "pagedown" or "+" => CourseMove.PageDown,
              "home" => CourseMove.Home,
              "end" => CourseMove.End,
              _ => (CourseMove?)null
            };
            if (move.HasValue) _display.ShowCourse(options, move.Value);
            continue;
          case "+" or "-":
            page = _display.Show(options, result, view, page + (key == "+" ? 1 : -1));
            continue;
          case "r":
            await Reset();
            break;
          case "n":
            if (!result.Passed || source == null) {
              _display.Show(options, result, view, page, Strings.FixExerciseMessage);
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

    _display.Complete(options.Exercises.Length);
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
    _display.Initialized(destination);
    return 0;
  }
}
