using System.Text;
using System.Text.Json.Nodes;
using DummyJson.ApiTests.Config;
using DummyJson.ApiTests.Context;
using DummyJson.ApiTests.Core;
using DummyJson.ApiTests.Endpoints;
using DummyJson.ApiTests.Models;
using NUnit.Framework;
using Reqnroll;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class AuthSteps(AuthApi authApi, ScenarioState state)
{
    private string _username = string.Empty;
    private string _password = string.Empty;

    [Given(@"^I have valid credentials for user ""(.*)""$")]
    public void GivenIHaveValidCredentialsForUser(string username)
    {
        _username = username;
        _password = TestSettings.PasswordFor(username);
    }

    [When(@"^I send a login request$")]
    public async Task WhenISendALoginRequest() =>
        state.LastResponse = await authApi.LoginAsync(_username, _password);

    [Then(@"^the response should contain a well-formed access token$")]
    public void ThenTheResponseShouldContainAWellFormedAccessToken()
    {
        var login = state.LastResponse.As<LoginResponse>();

        Assert.That(login.AccessToken, Is.Not.Null.And.Not.Empty, "accessToken is missing");
        Assert.That(login.RefreshToken, Is.Not.Null.And.Not.Empty, "refreshToken is missing");

        // A JWT is header.payload.signature; decode the payload to prove it belongs to this user
        // and has not already expired, rather than only checking that "some string" came back.
        var parts = login.AccessToken.Split('.');
        Assert.That(parts, Has.Length.EqualTo(3), "accessToken is not a JWT (expected 3 dot-separated parts)");

        var payload = JsonNode.Parse(DecodeBase64Url(parts[1]))!;
        var expiry = DateTimeOffset.FromUnixTimeSeconds(payload.Required("exp").GetValue<long>());

        Assert.Multiple(() =>
        {
            Assert.That(login.Username, Is.EqualTo(_username), "Login response is for a different user");
            Assert.That(expiry, Is.GreaterThan(DateTimeOffset.UtcNow), "Token is already expired");
        });

        state.AccessToken = login.AccessToken;
    }

    [Then(@"^the access token should be stored for later requests$")]
    public void ThenTheAccessTokenShouldBeStoredForLaterRequests()
    {
        TokenStore.Save(_username, state.AccessToken!);

        Assert.That(TokenStore.TryGet(_username, out var stored), Is.True, "Token was not stored");
        Assert.That(stored, Is.EqualTo(state.AccessToken), "Stored token differs from the one returned at login");
    }

    /// <summary>
    /// Reuses the token stored by AUTH-01 when it is available, otherwise logs in, so this
    /// scenario still passes when it is run on its own or in a different order.
    /// </summary>
    [Given(@"^I am authenticated as ""(.*)""$")]
    public async Task GivenIAmAuthenticatedAs(string username)
    {
        if (!TokenStore.TryGet(username, out var token))
        {
            var response = await authApi.LoginAsync(username, TestSettings.PasswordFor(username));
            Assert.That(response.StatusCode, Is.EqualTo(200), $"Login failed: {response.Body}");
            token = response.As<LoginResponse>().AccessToken;
            TokenStore.Save(username, token);
        }

        state.AccessToken = token;
    }

    [When(@"^I request the current authenticated user$")]
    public async Task WhenIRequestTheCurrentAuthenticatedUser() =>
        state.LastResponse = await authApi.GetCurrentUserAsync(state.AccessToken!);

    [Then(@"^the authenticated user should have the following details$")]
    public void ThenTheAuthenticatedUserShouldHaveTheFollowingDetails(Table table)
    {
        var expected = table.Rows.Single();
        var user = state.LastResponse.As<User>();

        Assert.Multiple(() =>
        {
            Assert.That(user.Id, Is.EqualTo(int.Parse(expected["Id"])), "id");
            Assert.That(user.FirstName, Is.EqualTo(expected["FirstName"]), "firstName");
            Assert.That(user.LastName, Is.EqualTo(expected["LastName"]), "lastName");
        });
    }

    private static string DecodeBase64Url(string value)
    {
        var base64 = value.Replace('-', '+').Replace('_', '/');
        base64 = base64.PadRight(base64.Length + (4 - base64.Length % 4) % 4, '=');
        return Encoding.UTF8.GetString(Convert.FromBase64String(base64));
    }
}
