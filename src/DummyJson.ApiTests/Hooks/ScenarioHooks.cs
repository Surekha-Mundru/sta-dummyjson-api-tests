using DummyJson.ApiTests.Context;
using Reqnroll;

namespace DummyJson.ApiTests.Hooks;

[Binding]
public sealed class ScenarioHooks(ScenarioContext scenarioContext, ScenarioState state, IReqnrollOutputHelper output)
{
    [BeforeScenario]
    public void LogScenarioStart() =>
        output.WriteLine($"=== {scenarioContext.ScenarioInfo.Title} [{string.Join(", ", scenarioContext.ScenarioInfo.Tags)}]");

    /// <summary>
    /// On failure, repeat the request under test at the end of the log so the cause is visible
    /// without scrolling through every supporting call.
    /// </summary>
    [AfterScenario]
    public void LogFailureContext()
    {
        if (scenarioContext.TestError is null || !state.HasResponse) return;

        var r = state.LastResponse;
        output.WriteLine("=== FAILURE CONTEXT ===");
        output.WriteLine($"Request: {r.Method.ToString().ToUpperInvariant()} {r.Url}");
        output.WriteLine($"Status: {r.StatusCode}");
        output.WriteLine($"Body: {r.Body}");
    }
}
