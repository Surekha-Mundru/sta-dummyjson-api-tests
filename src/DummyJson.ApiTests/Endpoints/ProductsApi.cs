using DummyJson.ApiTests.Core;
using DummyJson.ApiTests.Models;
using RestSharp;

namespace DummyJson.ApiTests.Endpoints;

/// <summary>Products resource: search, paginate, get, list and update.</summary>
public sealed class ProductsApi(ApiClient client)
{
    public Task<ApiResponse> SearchAsync(string term) =>
        client.SendAsync(Method.Get, "products/search", query: new Dictionary<string, string> { ["q"] = term });

    /// <summary>GET /products?limit=&amp;skip=&amp;select= — DummyJSON's pagination function.</summary>
    public Task<ApiResponse> GetPageAsync(int limit, int skip, string? select = null)
    {
        var query = new Dictionary<string, string>
        {
            ["limit"] = limit.ToString(),
            ["skip"] = skip.ToString()
        };
        if (!string.IsNullOrWhiteSpace(select)) query["select"] = select;
        return client.SendAsync(Method.Get, "products", query: query);
    }

    public Task<ApiResponse> GetAllAsync(string? select = null) =>
        GetPageAsync(limit: 0, skip: 0, select);

    public Task<ApiResponse> GetByIdAsync(int id) =>
        client.SendAsync(Method.Get, $"products/{id}");

    public Task<ApiResponse> UpdateTitleAsync(int id, string title) =>
        client.SendAsync(Method.Put, $"products/{id}", new UpdateProductTitleRequest(title));
}
