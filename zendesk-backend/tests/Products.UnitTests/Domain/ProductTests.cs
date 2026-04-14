using FluentAssertions;
using Products.Core.Entities;
using Products.Core.Events;
using Products.Core.Exceptions;

namespace Products.UnitTests.Domain;

public sealed class ProductTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateProduct()
    {
        var product = Product.Create("Widget", "A useful widget", 9.99m, "Red");

        product.Id.Should().NotBeEmpty();
        product.Name.Should().Be("Widget");
        product.Description.Should().Be("A useful widget");
        product.Price.Should().Be(9.99m);
        product.Colour.Value.Should().Be("Red");
        product.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_ShouldRaiseProductCreatedEvent()
    {
        var product = Product.Create("Widget", "desc", 1m, "Blue");

        var events = product.GetDomainEvents();
        events.Should().ContainSingle();
        events.First().Should().BeOfType<ProductCreatedEvent>();

        var createdEvent = (ProductCreatedEvent)events.First();
        createdEvent.ProductId.Should().Be(product.Id);
        createdEvent.Name.Should().Be("Widget");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithEmptyName_ShouldThrowDomainException(string? name)
    {
        var act = () => Product.Create(name!, "desc", 1m, "Blue");
        act.Should().Throw<DomainException>().WithMessage("Product name cannot be empty.");
    }

    [Fact]
    public void Create_WithNameExceeding200Chars_ShouldThrowDomainException()
    {
        var longName = new string('A', 201);
        var act = () => Product.Create(longName, "desc", 1m, "Blue");
        act.Should().Throw<DomainException>().WithMessage("Product name must not exceed 200 characters.");
    }

    [Fact]
    public void Create_WithNegativePrice_ShouldThrowDomainException()
    {
        var act = () => Product.Create("Widget", "desc", -0.01m, "Blue");
        act.Should().Throw<DomainException>().WithMessage("Product price cannot be negative.");
    }

    [Fact]
    public void Create_WithZeroPrice_ShouldSucceed()
    {
        var product = Product.Create("Free Widget", "desc", 0m, "Green");
        product.Price.Should().Be(0m);
    }

    [Fact]
    public void ClearDomainEvents_ShouldRemoveAllEvents()
    {
        var product = Product.Create("Widget", "desc", 1m, "Blue");

        product.ClearDomainEvents();

        product.GetDomainEvents().Should().BeEmpty();
    }

    [Fact]
    public void Create_TrimsWhitespaceFromName()
    {
        var product = Product.Create("  Widget  ", "desc", 1m, "Blue");
        product.Name.Should().Be("Widget");
    }
}
