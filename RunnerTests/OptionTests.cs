using FluentAssertions;
using Runner;

namespace RunnerTests;

public sealed class OptionTests {
  [Fact]
  public void Constructor_NullAndDefault_AreNone() {
    var option = new Option<string?>(null);

    option.IsNone.Should().BeTrue();
    option.IsSome.Should().BeFalse();
    option.Should().Be(Option<string?>.None);
    option.Should().Be(default(Option<string?>));
  }

  [Fact]
  public void Constructor_DefaultValueType_IsPresent() {
    var zero = new Option<int>(0);

    zero.IsSome.Should().BeTrue();
    zero.IsNone.Should().BeFalse();
    zero.Should().NotBe(Option<int>.None);
    zero.Match(value => value, () => -1).Should().Be(0);
  }

  [Theory]
  [InlineData(null, "absent")]
  [InlineData("", "present:")]
  [InlineData("abc", "present:abc")]
  public void Match_BothOverloads_SelectExactlyOneBranch(string? value, string expected) {
    var option = new Option<string?>(value);
    var calls = new List<string>();

    option.Match(text => calls.Add("present:" + text), () => calls.Add("absent"));

    calls.Should().ContainSingle().Which.Should().Be(expected);
    option.Match(text => "present:" + text, () => "absent").Should().Be(expected);
  }

  [Fact]
  public void Map_Some_TransformsValueAndType() {
    var length = new Option<string>("hello").Map(text => text.Length);

    length.Should().Be(new Option<int>(5));
  }

  [Fact]
  public void Map_None_SkipsMapper() {
    var result = Option<int>.None.Map<string>(_ => throw new InvalidOperationException());

    result.IsNone.Should().BeTrue();
  }

  [Fact]
  public void Map_NullResult_ReturnsNone() {
    new Option<int>(1).Map<string?>(_ => null).IsNone.Should().BeTrue();
  }
}
