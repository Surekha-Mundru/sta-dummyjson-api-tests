using DummyJson.ApiTests.Core;
using DummyJson.ApiTests.Models;
using RestSharp;

namespace DummyJson.ApiTests.Endpoints;

/// <summary>Users resource: filter, list and add.</summary>
public sealed class UsersApi(ApiClient client)
{
    /// <summary>GET /users/filter?key=..&amp;value=.. — limit=0 returns every match, not just the first page.</summary>
    public Task<ApiResponse> FilterAsync(string key, string value) =>
        client.SendAsync(Method.Get, "users/filter", query: new Dictionary<string, string>
        {
            ["key"] = key,
            ["value"] = value,
            ["limit"] = "0"
        });

    /// <summary>GET /users?limit=0 — the full list, optionally trimmed with select.</summary>
    public Task<ApiResponse> GetAllAsync(string? select = null)
    {
        var query = new Dictionary<string, string> { ["limit"] = "0" };
        if (select is not null) query["select"] = select;
        return client.SendAsync(Method.Get, "users", query: query);
    }

    public Task<ApiResponse> AddAsync(NewUserRequest user) =>
        client.SendAsync(Method.Post, "users/add", user);
}
