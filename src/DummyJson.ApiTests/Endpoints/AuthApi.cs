using DummyJson.ApiTests.Core;
using DummyJson.ApiTests.Models;
using RestSharp;

namespace DummyJson.ApiTests.Endpoints;

/// <summary>Auth resource: POST /auth/login and GET /auth/me.</summary>
public sealed class AuthApi(ApiClient client)
{
    public Task<ApiResponse> LoginAsync(string username, string password) =>
        client.SendAsync(Method.Post, "auth/login", new LoginRequest(username, password));

    public Task<ApiResponse> GetCurrentUserAsync(string accessToken) =>
        client.SendAsync(Method.Get, "auth/me", bearerToken: accessToken);
}
