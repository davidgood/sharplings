using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using Runner;

namespace RunnerTests;

public sealed class ExerciseJsonTests {
  [Theory]
  [InlineData("""{"Path":"a.cs","Hint":"help"}""")]
  [InlineData("""{"Path":"a.cs","Hint":"help","Expected":null}""")]
  public void Deserialize_AbsentExpectation_ReadsNone(string json) {
    var exercise = JsonSerializer.Deserialize<Exercise>(json);

    exercise.Path.Should().Be("a.cs");
    exercise.Hint.Should().Be("help");
    exercise.Expected.IsNone.Should().BeTrue();
  }

  [Theory]
  [InlineData(null)]
  [InlineData("")]
  [InlineData("  ")]
  [InlineData("null")]
  [InlineData("hello\n\"世界\"\\")]
  public void Serialize_Exercise_WritesScalarAndRoundTrips(string? value) {
    var exercise = new Exercise {
      Path = "a.cs", Hint = "help",
      Expected = value is null ? Option<string>.None : new Option<string>(value)
    };

    var json = JsonSerializer.Serialize(exercise);

    using var document = JsonDocument.Parse(json);
    document.RootElement.GetProperty("Expected").GetString().Should().Be(value);
    JsonSerializer.Deserialize<Exercise>(json).Should().Be(exercise);
  }

  [Theory]
  [InlineData("""{"Path":"a.cs"}""")]
  [InlineData("""{"Hint":"help"}""")]
  [InlineData("""{"Path":"a.cs","Hint":"help","Expected":123}""")]
  [InlineData("""{"Path":"a.cs","Hint":"help","Expected":{}}""")]
  public void Deserialize_MissingRequiredPropertyOrInvalidExpectation_ThrowsJsonException(string json) {
    Action deserialize = () => JsonSerializer.Deserialize<Exercise>(json);
    deserialize.Should().ThrowExactly<JsonException>();
  }

  [Fact]
  public void Converter_NumericOptions_HonorSerializerSettingsAndDistinguishZeroFromNone() {
    var options = new JsonSerializerOptions {
      Converters = { new OptionJsonConverter<int>() },
      NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString
    };
    const string json = """["0",null,"-5"]""";

    var values = JsonSerializer.Deserialize<Option<int>[]>(json, options);

    values.Should().NotBeNull();
    values.Should().Equal(new Option<int>(0), Option<int>.None, new Option<int>(-5));
    JsonSerializer.Serialize(values, options).Should().Be(json);
  }
}
