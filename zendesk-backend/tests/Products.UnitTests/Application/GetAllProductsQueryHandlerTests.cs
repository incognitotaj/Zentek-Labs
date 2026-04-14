using FluentAssertions;
using Moq;
using Products.Application.Queries.GetAllProducts;
using Products.Core.Entities;
using Products.Core.Interfaces;

namespace Products.UnitTests.Application;

public sealed class GetAllProductsQueryHandlerTests
{
    private readonly Mock<IProductRepository> _repositoryMock = new();
    private readonly GetAllProductsQueryHandler _handler;

    public GetAllProductsQueryHandlerTests()
    {
        _handler = new GetAllProductsQueryHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnAllProducts()
    {
        var products = new List<Product>
        {
            Product.Create("Widget A", "desc", 10m, "Red"),
            Product.Create("Widget B", "desc", 20m, "Blue")
        };

        _repositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.Should().HaveCount(2);
        result.Select(p => p.Name).Should().BeEquivalentTo("Widget A", "Widget B");
    }

    [Fact]
    public async Task Handle_WithNoProducts_ShouldReturnEmptyList()
    {
        _repositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<Product>());

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldMapProductFieldsCorrectly()
    {
        var product = Product.Create("Test Product", "Test Description", 49.99m, "Green");

        _repositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { product });

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        var dto = result.Single();
        dto.Name.Should().Be("Test Product");
        dto.Description.Should().Be("Test Description");
        dto.Price.Should().Be(49.99m);
        dto.Colour.Should().Be("Green");
    }
}
