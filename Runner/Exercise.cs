using System.Text.Json.Serialization;

namespace Runner;

internal readonly struct Exercise(string path, string hint, Option<string> expected) {
  public required string         Path     { get; init; } = path;
  public required string         Hint     { get; init; } = hint;
  
  [JsonConverter(typeof(OptionJsonConverter<string>))]
  public          Option<string> Expected { get; init; } = expected;
}