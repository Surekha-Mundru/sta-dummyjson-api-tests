namespace DummyJson.ApiTests.Config;

/// <summary>
/// Central place for environment configuration. Every value can be overridden with an
/// environment variable so the same suite runs locally and in CI without code changes.
/// </summary>
public static class TestSettings
{
    public static string BaseUrl =>
        Environment.GetEnvironmentVariable("DUMMYJSON_BASE_URL") ?? "https://dummyjson.com/";

    public static int TimeoutSeconds =>
        int.TryParse(Environment.GetEnvironmentVariable("DUMMYJSON_TIMEOUT_SECONDS"), out var t) ? t : 30;

    /// <summary>
    /// DummyJSON publishes its demo credentials, so a default is safe here. In a real project
    /// these would come only from a secret store / CI secret, never from source control.
    /// </summary>
    public static string PasswordFor(string username) =>
        Environment.GetEnvironmentVariable("DUMMYJSON_PASSWORD")
        ?? (username == "emilys"
            ? "emilyspass"
            : throw new InvalidOperationException(
                $"No password configured for '{username}'. Set DUMMYJSON_PASSWORD."));
}
