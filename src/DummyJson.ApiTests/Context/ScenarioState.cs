using DummyJson.ApiTests.Core;

namespace DummyJson.ApiTests.Context;

/// <summary>
/// Per-scenario state shared between step classes through Reqnroll's context injection.
/// Only the request a "When" step makes is stored as LastResponse; supporting lookups used
/// for cross-checks never overwrite it.
/// </summary>
public sealed class ScenarioState
{
    private ApiResponse? _lastResponse;

    public ApiResponse LastResponse
    {
        get => _lastResponse ?? throw new InvalidOperationException("No request has been sent in this scenario yet.");
        set => _lastResponse = value;
    }

    public bool HasResponse => _lastResponse is not null;

    public string? AccessToken { get; set; }
}
