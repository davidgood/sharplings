using System.Text.Json;
using System.Text.Json.Serialization;

namespace Runner;

public readonly record struct Option<T> {
  private readonly T _value;

  private Option(T value) {
    _value = value;
    IsSome = value is not null;
  }

  public        bool      IsSome { get; }
  public        bool      IsNone => !IsSome;
  public static Option<T> None   => default;

  public static Option<T> Some(T value) {
    return new Option<T>(value);
  }

  public TResult Match<TResult>(Func<T, TResult> some, Func<TResult> none) {
    return IsSome ? some(_value) : none();
  }

  public Option<TResult> Map<TResult>(Func<T, TResult> map) {
    return IsSome ? Option<TResult>.Some(map(_value)) : Option<TResult>.None;
  }
}


public sealed class OptionJsonConverter<T> : JsonConverter<Option<T>> {
  public override Option<T> Read(
    ref Utf8JsonReader    reader,
    Type                  typeToConvert,
    JsonSerializerOptions options) {

    if (reader.TokenType == JsonTokenType.Null)
      return Option<T>.None;

    var value = JsonSerializer.Deserialize<T>(ref reader, options);

    return value is null
      ? Option<T>.None
      : Option<T>.Some(value);
  }

  public override void Write(
    Utf8JsonWriter        writer,
    Option<T>             value,
    JsonSerializerOptions options) {

    var element = value.Match(
                              some => JsonSerializer.SerializeToElement(some, options),
                              () => JsonSerializer.SerializeToElement<object?>(null, options));

    element.WriteTo(writer);
  }
}
