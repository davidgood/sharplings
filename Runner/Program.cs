using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

try {
  return await Start(args);
}
catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or Win32Exception) {
  Console.Error.WriteLine(e.Message);
  return 2;
}

static async Task<int> Start(string[] args) {
  var templates = Path.Combine(AppContext.BaseDirectory, "course");
  if (args is ["init"]) {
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
    Console.WriteLine($"Open {destination} in your editor. Then run cd sharplings and sharplings.");
    return 0;
  }

  if (args is not ([] or ["watch"] or ["check"] or ["list"] or ["hint"] or ["run"] or ["reset"])) {
    Console.WriteLine("Usage: sharplings [init|watch|check|list|hint|run|reset]");
    return args is ["--help" or "-h"] ? 0 : 2;
  }

  var here = new DirectoryInfo(Environment.CurrentDirectory);
  while (here != null && !File.Exists(Path.Combine(here.FullName, "sharplings.csproj"))
                      && !File.Exists(Path.Combine(here.FullName, "sharplings.slnx")))
    here = here.Parent;
  if (here == null) {
    Console.Error.WriteLine("Open your course directory or run sharplings init first.");
    return 2;
  }

  var root = File.Exists(Path.Combine(here.FullName, "sharplings.slnx"))
    ? Path.Combine(here.FullName, "sharplings")
    : here.FullName;
  var course   = JsonSerializer.Deserialize<Exercise[]>(File.ReadAllText(Path.Combine(templates, "course.json")))!;
  var state    = Path.Combine(root,  ".sharplings");
  var progress = Path.Combine(state, "progress.txt");

  string FileFor(Exercise e) {
    return Path.GetFullPath(e.Path, root);
  }

  string Starter(Exercise e) {
    return Path.Combine(state, "original", e.Path + ".txt");
  }

  var done = File.Exists(progress) ? File.ReadAllLines(progress).ToList() : new List<string>();

  string Stamp(Exercise e, string text) {
    return e.Path + " " + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
  }

  int Current() {
    var i = 0;
    while (i < Math.Min(done.Count, course.Length) && File.Exists(FileFor(course[i]))
                                                   && done[i] == Stamp(course[i],
                                                                       File.ReadAllText(FileFor(course[i])))) i++;
    done.RemoveRange(i, done.Count - i);
    return i;
  }

  var index = Current();

  void ListCourse() {
    for (var i = 0; i < course.Length; i++)
      Console.WriteLine($"{(i < index ? "[x]" : i == index ? " > " : "[ ]")} {course[i].Path}");
  }

  if (args is ["list"]) {
    ListCourse();
    return 0;
  }

  if (args is ["check"]) {
    foreach (var item in course) {
      Console.WriteLine(item.Path);
      var file = FileFor(item);
      if (!File.Exists(file) || !await Checker.Check(item, file, File.ReadAllText(file))) return 1;
    }

    Console.WriteLine($"All {course.Length} exercises passed.");
    return 0;
  }

  foreach (var item in course) {
    var original = Starter(item);
    if (File.Exists(original)) continue;
    Directory.CreateDirectory(Path.GetDirectoryName(original)!);
    File.Copy(Path.Combine(templates, item.Path), original);
  }

  Task<string?>? input = null;

  Task<string?> PendingKey() {
    return input ??= Task.Run(() => Console.IsInputRedirected
                                ? Console.ReadLine()
                                : Console.ReadKey(true).KeyChar.ToString());
  }

  async Task<string?> ReadCommand() {
    var value = await PendingKey();
    input = null;
    return value?.Trim().ToLowerInvariant();
  }

  Console.WriteLine("sharplings | CS 111");
  while (index < course.Length) {
    var item = course[index];
    if (args is ["hint"]) {
      Console.WriteLine(item.Hint);
      return 0;
    }

    var path = FileFor(item);

    string? Read() {
      return File.Exists(path) ? File.ReadAllText(path) : null;
    }

    var source = Read();
    var passed = false;
    if (args is not ["reset"]) {
      if (source == null) Console.WriteLine("Missing exercise. Press r to restore it.");
      else passed = await Checker.Check(item, path, source);
      if (args is ["run"]) return passed ? 0 : 1;
      if (source != Read()) continue;
      Console.WriteLine(passed ? "Passed! Press n to continue." : "Edit the file and save to retry.");
    }

    var bars = 24 * index / course.Length;
    Console.WriteLine($"[{new string('#', bars)}{new string('-', 24 - bars)}] {index}/{course.Length}\n{path}");
    Console.WriteLine("[h] hint  [l] list  [r] reset  [q] quit");
    while (true) {
      string? key;
      if (args is ["reset"]) {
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

      if (key is null or "q") return 0;
      if (key == "h") Console.WriteLine(item.Hint);
      if (key == "l") {
        ListCourse();
        Console.WriteLine($"Current: {path}");
      }

      if (key == "r") {
        Console.WriteLine($"Discard edits to {item.Path}? [y/N]");
        if (await ReadCommand() is "y" or "yes") {
          Directory.CreateDirectory(Path.GetDirectoryName(path)!);
          File.Copy(Starter(item), path, true);
        }

        if (args is ["reset"]) return 0;
        break;
      }

      if (key != "n") continue;
      if (!passed || source == null) {
        Console.WriteLine("Fix this exercise first.");
        continue;
      }

      done.Add(Stamp(item, source));
      index = Current();
      File.WriteAllLines(progress + ".tmp", done);
      File.Move(progress          + ".tmp", progress, true);
      break;
    }
  }

  Console.WriteLine($"{course.Length}/{course.Length} complete. Congratulations!");
  return 0;
}


internal record Exercise(string Path, string Hint, string? Expected);