using System.Net.Http.Json;

namespace Products.IntegrationTests.Helpers;

public static class AuthTokenHelper
{
    public static async Task<string> GetTokenAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/api/auth/token", new
        {
            Username = "testuser",
            Password = "testpass"
        });

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<TokenResponse>();
        return result!.Token;
    }

    private sealed record TokenResponse(string Token);
}
