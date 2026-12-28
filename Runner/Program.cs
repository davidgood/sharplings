using System.ComponentModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Runner.Resources;
using Spectre.Console;
namespace Runner;

public static class SharplingRunner {
  public static async Task<int> Main(string[] args) {
    
    Console.OutputEncoding       = Encoding.UTF8;
    Console.InputEncoding        = Encoding.UTF8;
    CultureInfo.CurrentCulture   = CultureInfo.CurrentCulture;
    CultureInfo.CurrentUICulture = CultureInfo.CurrentCulture; 
    
    try {
      return await Start(args);
    }
    catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or Win32Exception) {
      await Console.Error.WriteLineAsync(e.Message);
      return 2;
    }
  }

  private static async Task<int> Start(string[] args) {
    var templatesDir = Path.Combine(AppContext.BaseDirectory, "course");
    if (args is ["init"]) {
      return Initialize(templatesDir);
    }

    if (args is not ([] or ["watch"] or ["check"] or ["list"] or ["hint"] or ["run"] or ["reset"])) {
      Console.WriteLine(Strings.UsageHelp);
      return args is ["--help" or "-h"] ? 0 : 2;
    }

    // 
    //  Check that we have the course files to work with
    //
    var here = new DirectoryInfo(Environment.CurrentDirectory);
    while (here != null && !File.Exists(Path.Combine(here.FullName, "sharplings.csproj"))
                        && !File.Exists(Path.Combine(here.FullName, "sharplings.slnx")))
      here = here.Parent;
    if (here == null) {
      await Console.Error.WriteLineAsync(Strings.MissingCourseFilesError);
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
                                                            Path.Combine(templatesDir, "course.json")))!;
    var stateDir    = Path.Combine(root,  ".sharplings");
    var progress = Path.Combine(stateDir, "progress.txt");

    var completed = File.Exists(progress) ? (await File.ReadAllLinesAsync(progress)).ToList() : new List<string>();
    
    var options      = new RunnerOptions(args, 0, exercises, root, completed, stateDir, progress);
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
      File.Copy(Path.Combine(templatesDir, item.Path), original);
    }

    //
    //  Display status and menu
    //
    var status  = await Run(options);

    Console.WriteLine(Strings.CompleteCongratulations, exercises.Length, exercises.Length);
    return 0;
    
  }

  private static async Task<int> PerformCheck(Exercise[] exercises, string root) {
    foreach (var item in exercises) {
      Console.WriteLine(item.Path);
      var file = FileFor(item, root);
      if (!File.Exists(file) || !await Checker.Compile(item, file, await File.ReadAllTextAsync(file)))
        return 1;
    }

    Console.WriteLine(Strings.AllExercisesPassed, exercises.Length);
    return 0;
  }
  
  private static string Stamp(Exercise e, string text) {
    return e.Path + " " + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
  }
  
  private static int Current(RunnerOptions options) {
    var i = 0;
    while (i < Math.Min(options.Completed.Count, options.Exercises.Length) && File.Exists(FileFor(options.Exercises[i], options.RootPath))
                                                           && options.Completed[i] == Stamp(options.Exercises[i],
                                                                File.ReadAllText(FileFor(options.Exercises[i], options.RootPath)))) i++;
    options.Completed.RemoveRange(i, options.Completed.Count - i);
    return i;
  }
  
  private static string Starter(Exercise e, string stateDir) {
    return Path.Combine(stateDir, "original", e.Path + ".txt");
  }
  
  private static void ListCourse(Exercise[] exercises, int currentIndex) {
    const string checkMark     = "[Green3][[\u2714]]";
    const string currentMarker = "[Yellow1][[>]]";
    const string incomplete    = "[White][[ ]]";
    
    for (var i = 0; i < exercises.Length; i++) {
      AnsiConsole.MarkupLine("{0} {1}[/]", 
                             (i  < currentIndex ? checkMark : 
                               i == currentIndex ? 
                                 currentMarker : 
                                 incomplete ),
                             exercises[i].Path);
    }
  }
  
  private static string FileFor(Exercise e, string root) {
    return Path.GetFullPath(e.Path, root);
  }

  private static async Task<int> Run(RunnerOptions options) {
    AnsiConsole.MarkupLine(Strings.Header);
    
    Task<string?>? input = null;
    while (options.CurrentIndex < options.Exercises.Length) {
      var item = options.Exercises[options.CurrentIndex];
      if (options.Args is ["hint"]) {
        Console.WriteLine(item.Hint);
        return 0;
      }

      var path = FileFor(item, options.RootPath);

      var source = Read();
      var passed = false;
      if (options.Args is not ["reset"]) {
        if (source == null) Console.WriteLine(Strings.MissingExerciseMessage);
        else passed = await Checker.Compile(item, path, source);
        if (options.Args is ["run"]) return passed ? 0 : 1;
        if (source != Read()) continue;
        AnsiConsole.MarkupLine(passed ? Strings.PassedMessage : Strings.RetryMessage);
      }

      //
      //  Current progress indicator
      //
      var bars         = options.Exercises.Length;
      var completedHashes = new string('#', options.CurrentIndex - 1);
      var remaining       = new string('-', bars                 - options.CurrentIndex);
      AnsiConsole.MarkupLine(Strings.Progress, completedHashes , remaining, options.CurrentIndex, options.Exercises.Length);
      AnsiConsole.MarkupLine(Strings.CurrentExercise, path);
      AnsiConsole.Markup(Strings.Menu);
      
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
            Console.WriteLine(item.Hint);
            break;
          case "l":
            Console.WriteLine();
            ListCourse(options.Exercises, options.CurrentIndex);
            AnsiConsole.MarkupLine(Strings.CurrentExercise, path);
            break;
          case "r":
            Console.WriteLine(Strings.DiscardEdits, item.Path);
            if (await ReadCommand() is "y" or "yes") {
              Directory.CreateDirectory(Path.GetDirectoryName(path)!);
              File.Copy(Starter(item, options.StateDir), path, true);
            }
            if (options.Args is ["reset"]) return 0;
            break;
          case "n": 
            continue;
        }

        if (!passed || source == null) {
          Console.WriteLine(Strings.FixExerciseMessage);
          continue;
        }

        options.Completed.Add(Stamp(item, source));
        options.CurrentIndex = Current(options);
        await File.WriteAllLinesAsync(options.Progress + ".tmp", options.Completed);
        File.Move(options.Progress + ".tmp", options.Progress, true);
        break;
      }

      continue;

      string? Read() {
        return File.Exists(path) ? File.ReadAllText(path) : null;
      }
    }

    return 0;
    
    async Task<string?> ReadCommand() {
      var value = await PendingKey();
      input = null;
      return value?.Trim().ToLowerInvariant();
    }

    Task<string?> PendingKey() {
      return input ??= Task.Run(() => Console.IsInputRedirected
                                  ? Console.ReadLine()
                                  : Console.ReadKey(true).KeyChar.ToString());
    }
  }

  private static int Initialize(string templates) {
    var destination = Path.GetFullPath("sharplings");
    if (Directory.Exists(destination)) {
      Console.Error.WriteLine($"Already exists: {destination}");
      return 2;
    }

    foreach (var file in Directory.EnumerateFiles(templates, "*", SearchOption.AllDirectories)) {
      var target = Path.Combine(destination, Path.GetRelativePath(templates, file));
      Directory.CreateDirectory(Path.GetDirectoryName(target)!);
      File.Copy(file, target);
    }

    File.WriteAllText(Path.Combine(destination, ".gitignore"), ".sharplings/\nbin/\nobj/\n");
    AnsiConsole.MarkupLineInterpolated($"Open [green]{destination}[/] in your editor. Then run cd sharplings and sharplings.");
    return 0;
  }
}