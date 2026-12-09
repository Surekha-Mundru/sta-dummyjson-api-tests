using DummyJson.ApiTests.Core;
using DummyJson.ApiTests.Models;
using RestSharp;

namespace DummyJson.ApiTests.Endpoints;

/// <summary>Carts resource: add and delete.</summary>
public sealed class CartsApi(ApiClient client)
{
    public Task<ApiResponse> AddAsync(AddCartRequest cart) =>
        client.SendAsync(Method.Post, "carts/add", cart);

    public Task<ApiResponse> DeleteAsync(int cartId) =>
        client.SendAsync(Method.Delete, $"carts/{cartId}");
}
