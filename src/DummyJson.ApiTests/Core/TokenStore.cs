using System.Collections.Concurrent;

namespace DummyJson.ApiTests.Core;

/// <summary>
/// Run-wide store for access tokens. A token obtained once is reused by later scenarios,
/// but every scenario can still log in on its own if run in isolation or in a different order.
/// </summary>
public static class TokenStore
{
    private static readonly ConcurrentDictionary<string, string> Tokens = new(StringComparer.OrdinalIgnoreCase);

    public static void Save(string username, string token) => Tokens[username] = token;

    public static bool TryGet(string username, out string token)
    {
        var found = Tokens.TryGetValue(username, out var value);
        token = value ?? string.Empty;
        return found;
    }
}
