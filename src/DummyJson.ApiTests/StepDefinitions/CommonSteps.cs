using DummyJson.ApiTests.Context;
using NUnit.Framework;
using Reqnroll;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class CommonSteps(ScenarioState state)
{
    [Then(@"^the response status code should be (\d+)$")]
    public void ThenTheResponseStatusCodeShouldBe(int expected) =>
        Assert.That(state.LastResponse.StatusCode, Is.EqualTo(expected),
            $"Unexpected status for {state.LastResponse.Method} {state.LastResponse.Url}. Body: {state.LastResponse.Body}");
}
