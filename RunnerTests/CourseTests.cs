using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using FluentAssertions;
using Runner;

namespace RunnerTests;

/// <summary>Runs the course in this checkout, not the copy in the build output, which can be out of date.</summary>
[Trait("Category", "Integration")]
public sealed class CourseTests {
  private static readonly string Root = typeof(CourseTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                                                           .Single(a => a.Key == "RepositoryRoot").Value!;
  private static readonly string Course    = Path.Combine(Root, "sharplings");
  private static readonly string Solutions = Path.Combine(Root, "RunnerTests", "Solutions");

  private static readonly Exercise[] Exercises =
    JsonSerializer.Deserialize<Exercise[]>(File.ReadAllText(Path.Combine(Course, "course.json")))!;

  [Fact]
  public void Catalog_MatchesExerciseAndSolutionFiles() {
    var catalog = Exercises.Select(e => e.Path).ToArray();

    catalog.Should().OnlyHaveUniqueItems();
    ExerciseFiles(Course).Should().BeEquivalentTo(catalog);
    ExerciseFiles(Solutions).Should().BeEquivalentTo(catalog);
  }

  [Fact]
  public async Task Solutions_AllPass() {
    var results = await RunAll(Solutions);

    results.Where(r => !r.Result.Passed).Select(Describe).Should().BeEmpty();
  }

  [Fact]
  public async Task Exercises_AllFailUntilSolved() {
    var results = await RunAll(Course);

    // The first exercise only introduces the course.
    results.Where(r => r.Result.Passed).Select(r => r.Path).Should().Equal(Exercises[0].Path);
  }

  // Exercise folders are the numbered modules and the quizzes. This skips bin, obj and saved progress.
  private static IEnumerable<string> ExerciseFiles(string root) =>
    Directory.EnumerateDirectories(root)
             .Where(d => char.IsDigit(Path.GetFileName(d)[0]) || Path.GetFileName(d) == "quizzes")
             .SelectMany(d => Directory.EnumerateFiles(d, "*.cs"))
             .Select(f => Path.GetRelativePath(root, f).Replace('\\', '/'));

  private static async Task<(string Path, CheckResult Result)[]> RunAll(string root) {
    var results = new ConcurrentDictionary<string, CheckResult>();
    // A few at a time keeps this quick without pushing programs past the runner's time limit.
    var limit = new ParallelOptions { MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount / 2, 1, 4) };
    await Parallel.ForEachAsync(Exercises, limit, async (exercise, _) => {
      var path = Path.Combine(root, exercise.Path);
      results[exercise.Path] = await new Compiler().Compile(exercise, path, await File.ReadAllTextAsync(path));
    });
    return Exercises.Select(e => (e.Path, results[e.Path])).ToArray();
  }

  private static string Describe((string Path, CheckResult Result) item) =>
    $"{item.Path}: {item.Result.Status} {item.Result.StandardError}" +
    string.Join("; ", item.Result.Diagnostics.Select(d => $"{d.Id} {d.Message}"));
}
