using FluentAssertions;
using Moq;
using Products.Application.Queries.GetProductsByColour;
using Products.Core.Entities;
using Products.Core.Interfaces;

namespace Products.UnitTests.Application;

public sealed class GetProductsByColourQueryHandlerTests
{
    private readonly Mock<IProductRepository> _repositoryMock = new();
    private readonly GetProductsByColourQueryHandler _handler;

    public GetProductsByColourQueryHandlerTests()
    {
        _handler = new GetProductsByColourQueryHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnProductsMatchingColour()
    {
        var redProducts = new List<Product>
        {
            Product.Create("Red Widget", "desc", 10m, "Red"),
            Product.Create("Red Gadget", "desc", 25m, "Red")
        };

        _repositoryMock
            .Setup(r => r.GetByColourAsync("Red", It.IsAny<CancellationToken>()))
            .ReturnsAsync(redProducts);

        var result = await _handler.Handle(
            new GetProductsByColourQuery("Red"), CancellationToken.None);

        result.Should().HaveCount(2);
        result.All(p => p.Colour == "Red").Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldPassColourToRepository()
    {
        const string colour = "Blue";

        _repositoryMock
            .Setup(r => r.GetByColourAsync(colour, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<Product>());

        await _handler.Handle(new GetProductsByColourQuery(colour), CancellationToken.None);

        _repositoryMock.Verify(
            r => r.GetByColourAsync(colour, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNoProductsMatchColour_ShouldReturnEmptyList()
    {
        _repositoryMock
            .Setup(r => r.GetByColourAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<Product>());

        var result = await _handler.Handle(
            new GetProductsByColourQuery("Purple"), CancellationToken.None);

        result.Should().BeEmpty();
    }
}
