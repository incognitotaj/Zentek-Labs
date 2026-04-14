using System.Net;
using FluentAssertions;
using Products.IntegrationTests.Helpers;

namespace Products.IntegrationTests.Controllers;

public sealed class HealthControllerIntegrationTests : IClassFixture<ProductsWebApplicationFactory>
{
    private readonly HttpClient _client;

    public HealthControllerIntegrationTests(ProductsWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetHealth_ShouldReturn200_WithoutAuthentication()
    {
        var response = await _client.GetAsync("/api/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetHealth_ShouldReturnHealthyStatus()
    {
        var response = await _client.GetAsync("/api/health");
        var content = await response.Content.ReadAsStringAsync();

        content.Should().Contain("Healthy");
    }
}
