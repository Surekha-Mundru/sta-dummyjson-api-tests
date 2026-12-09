using System.Diagnostics;
using DummyJson.ApiTests.Config;
using Reqnroll;
using RestSharp;

namespace DummyJson.ApiTests.Core;

/// <summary>
/// Thin wrapper over RestSharp. It owns transport concerns only (base URL, timeouts, auth header,
/// logging) and never asserts anything, so endpoint classes and steps stay free of HTTP plumbing.
/// </summary>
public sealed class ApiClient(IReqnrollOutputHelper output)
{
    // One RestClient per test run: it is thread-safe and reusing it avoids socket exhaustion.
    private static readonly Lazy<RestClient> Client = new(() => new RestClient(
        new RestClientOptions(TestSettings.BaseUrl)
        {
            Timeout = TimeSpan.FromSeconds(TestSettings.TimeoutSeconds),
            ThrowOnAnyError = false
        }));

    private const int MaxLoggedBodyLength = 1500;

    public async Task<ApiResponse> SendAsync(
        Method method,
        string resource,
        object? body = null,
        IReadOnlyDictionary<string, string>? query = null,
        string? bearerToken = null)
    {
        var request = new RestRequest(resource, method);

        if (query is not null)
            foreach (var (key, value) in query)
                request.AddQueryParameter(key, value);

        if (body is not null)
            request.AddJsonBody(body);

        if (!string.IsNullOrWhiteSpace(bearerToken))
            request.AddHeader("Authorization", $"Bearer {bearerToken}");

        var stopwatch = Stopwatch.StartNew();
        var response = await Client.Value.ExecuteAsync(request);
        stopwatch.Stop();

        // A status code of 0 means the request never got a response (DNS, TLS, timeout...).
        // Fail loudly here rather than letting a confusing assertion fail later.
        var url = response.ResponseUri?.ToString() ?? $"{TestSettings.BaseUrl}{resource}";

        if (response.StatusCode == 0)
            throw new HttpRequestException(
                $"{method} {url} failed without a response: {response.ErrorMessage}", response.ErrorException);

        var result = new ApiResponse(method, url, (int)response.StatusCode, response.Content ?? string.Empty, stopwatch.Elapsed);
        Log(result, body);
        return result;
    }

    private void Log(ApiResponse response, object? body)
    {
        output.WriteLine($"--> {response.Method.ToString().ToUpperInvariant()} {response.Url}");
        if (body is not null)
            output.WriteLine($"    Request body: {System.Text.Json.JsonSerializer.Serialize(body, JsonDefaults.Options)}");
        output.WriteLine($"<-- {response.StatusCode} in {response.Elapsed.TotalMilliseconds:F0} ms");
        output.WriteLine($"    Response body: {Truncate(response.Body)}");
    }

    private static string Truncate(string value) =>
        value.Length <= MaxLoggedBodyLength ? value : value[..MaxLoggedBodyLength] + " ...[truncated]";
}
