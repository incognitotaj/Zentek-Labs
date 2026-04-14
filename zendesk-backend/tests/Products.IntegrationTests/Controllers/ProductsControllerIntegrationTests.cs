using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Products.Application.DTOs;
using Products.IntegrationTests.Helpers;

namespace Products.IntegrationTests.Controllers;

public sealed class ProductsControllerIntegrationTests
    : IClassFixture<ProductsWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    public ProductsControllerIntegrationTests(ProductsWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task AuthorizeClientAsync()
    {
        var token = await AuthTokenHelper.GetTokenAsync(_client);
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    [Fact]
    public async Task GetProducts_WithoutToken_ShouldReturn401()
    {
        _client.DefaultRequestHeaders.Authorization = null;

        var response = await _client.GetAsync("/api/products");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateProduct_WithoutToken_ShouldReturn401()
    {
        _client.DefaultRequestHeaders.Authorization = null;

        var response = await _client.PostAsJsonAsync("/api/products", new
        {
            Name = "Widget",
            Description = "desc",
            Price = 10m,
            Colour = "Red"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateProduct_WithValidData_ShouldReturn201()
    {
        await AuthorizeClientAsync();

        var request = new CreateProductRequest("Test Widget", "A test product", 29.99m, "Blue");
        var response = await _client.PostAsJsonAsync("/api/products", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var product = await response.Content.ReadFromJsonAsync<ProductDto>(_jsonOptions);
        product.Should().NotBeNull();
        product!.Name.Should().Be("Test Widget");
        product.Colour.Should().Be("Blue");
        product.Price.Should().Be(29.99m);
    }

    [Fact]
    public async Task CreateProduct_WithInvalidData_ShouldReturn400()
    {
        await AuthorizeClientAsync();

        var request = new { Name = "", Description = "desc", Price = -1m, Colour = "" };
        var response = await _client.PostAsJsonAsync("/api/products", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetProducts_AfterCreating_ShouldReturnAllProducts()
    {
        await AuthorizeClientAsync();

        await _client.PostAsJsonAsync("/api/products",
            new CreateProductRequest("Product 1", "desc", 10m, "Red"));
        await _client.PostAsJsonAsync("/api/products",
            new CreateProductRequest("Product 2", "desc", 20m, "Green"));

        var response = await _client.GetAsync("/api/products");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>(_jsonOptions);
        products.Should().NotBeNull();
        products!.Count.Should().BeGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task GetProducts_FilterByColour_ShouldReturnOnlyMatchingProducts()
    {
        await AuthorizeClientAsync();

        await _client.PostAsJsonAsync("/api/products",
            new CreateProductRequest("Red Widget", "desc", 15m, "Red"));
        await _client.PostAsJsonAsync("/api/products",
            new CreateProductRequest("Blue Widget", "desc", 15m, "Blue"));

        var response = await _client.GetAsync("/api/products?colour=Red");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>(_jsonOptions);
        products.Should().NotBeNull();
        products!.Should().AllSatisfy(p => p.Colour.Should().BeEquivalentTo("Red"));
    }

    [Fact]
    public async Task GetProducts_FilterByNonExistentColour_ShouldReturnEmptyList()
    {
        await AuthorizeClientAsync();

        var response = await _client.GetAsync("/api/products?colour=Invisible");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>(_jsonOptions);
        products.Should().NotBeNull();
        products!.Should().BeEmpty();
    }
}
