namespace Runner;

internal readonly struct Exercise(string path, string hint, Option<string> expected) {
  public required string         Path     { get; init; } = path;
  public required string         Hint     { get; init; } = hint;
  public          Option<string> Expected { get; init; } = expected;
}