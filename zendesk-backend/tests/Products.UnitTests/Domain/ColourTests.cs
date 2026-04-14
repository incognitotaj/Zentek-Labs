using FluentAssertions;
using Products.Core.Exceptions;
using Products.Core.ValueObjects;

namespace Products.UnitTests.Domain;

public sealed class ColourTests
{
    [Theory]
    [InlineData("Red")]
    [InlineData("blue")]
    [InlineData("  Green  ")]
    public void Create_WithValidValue_ShouldSucceed(string value)
    {
        var colour = Colour.Create(value);
        colour.Value.Should().Be(value.Trim());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithEmptyValue_ShouldThrowDomainException(string? value)
    {
        var act = () => Colour.Create(value!);
        act.Should().Throw<DomainException>().WithMessage("Colour cannot be empty.");
    }

    [Fact]
    public void Create_WithValueExceeding50Chars_ShouldThrowDomainException()
    {
        var longValue = new string('A', 51);
        var act = () => Colour.Create(longValue);
        act.Should().Throw<DomainException>().WithMessage("Colour must not exceed 50 characters.");
    }

    [Fact]
    public void Equals_ShouldBeCaseInsensitive()
    {
        var red1 = Colour.Create("Red");
        var red2 = Colour.Create("red");

        red1.Should().Be(red2);
        red1.GetHashCode().Should().Be(red2.GetHashCode());
    }

    [Fact]
    public void Equals_DifferentColours_ShouldNotBeEqual()
    {
        var red = Colour.Create("Red");
        var blue = Colour.Create("Blue");

        red.Should().NotBe(blue);
    }
}
