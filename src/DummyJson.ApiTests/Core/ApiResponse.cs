using System.Text.Json;
using System.Text.Json.Nodes;
using RestSharp;

namespace DummyJson.ApiTests.Core;

/// <summary>
/// Immutable snapshot of an HTTP exchange. Keeping the raw body lets each assertion choose
/// between typed deserialisation (for readable checks) and raw JSON (for structural checks).
/// </summary>
public sealed record ApiResponse(Method Method, string Url, int StatusCode, string Body, TimeSpan Elapsed)
{
    private JsonNode? _json;

    public JsonNode Json => _json ??= JsonNode.Parse(Body)
        ?? throw new InvalidOperationException($"Response body from {Url} was not valid JSON.");

    public T As<T>() => JsonSerializer.Deserialize<T>(Body, JsonDefaults.Options)
        ?? throw new InvalidOperationException($"Could not deserialise response from {Url} to {typeof(T).Name}.");
}

public static class JsonDefaults
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
}
