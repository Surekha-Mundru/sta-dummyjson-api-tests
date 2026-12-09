using System.Globalization;
using System.Text.Json.Nodes;
using DummyJson.ApiTests.Context;
using DummyJson.ApiTests.Core;
using DummyJson.ApiTests.Endpoints;
using DummyJson.ApiTests.Models;
using NUnit.Framework;
using Reqnroll;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class UserSteps(UsersApi usersApi, ScenarioState state)
{
    private string _filterKey = string.Empty;
    private string _filterValue = string.Empty;

    private Dictionary<string, string> _personal = new();
    private Hair? _hair;
    private UserAddress? _address;
    private NewUserRequest? _submitted;

    // ---------- Red hair ----------

    [When(@"^I filter users where ""(.*)"" is ""(.*)""$")]
    public async Task WhenIFilterUsersWhereIs(string key, string value)
    {
        _filterKey = key;
        _filterValue = value;
        state.LastResponse = await usersApi.FilterAsync(key, value);
    }

    [Then(@"^the filter should return (\d+) users$")]
    public void ThenTheFilterShouldReturnUsers(int expected)
    {
        var result = state.LastResponse.As<UserListResponse>();

        Assert.Multiple(() =>
        {
            Assert.That(result.Total, Is.EqualTo(expected), "'total' reported by the API");
            Assert.That(result.Users, Has.Count.EqualTo(expected), "number of users actually returned");
        });
    }

    [Then(@"^every returned user should have hair colour ""(.*)""$")]
    public void ThenEveryReturnedUserShouldHaveHairColour(string colour)
    {
        var offenders = state.LastResponse.As<UserListResponse>().Users
            .Where(u => u.Hair?.Color != colour)
            .Select(u => $"{u.Id} ({u.Hair?.Color ?? "no hair data"})")
            .ToList();

        Assert.That(offenders, Is.Empty, $"Users returned by the filter without {colour} hair");
    }

    /// <summary>
    /// The filter endpoint could be wrong in a way that is self-consistent (total == users.Count).
    /// Counting across the unfiltered list checks it against a second source.
    /// </summary>
    [Then(@"^the filtered count should match an independent count across all users$")]
    public async Task ThenTheFilteredCountShouldMatchAnIndependentCount()
    {
        var filteredTotal = state.LastResponse.As<UserListResponse>().Total;

        var all = await usersApi.GetAllAsync(select: _filterKey.Split('.')[0]);
        Assert.That(all.StatusCode, Is.EqualTo(200), "Could not fetch the full user list");

        var users = all.Json.Required("users").AsArray();
        var independentCount = users.Count(u => u.Select(_filterKey)?.GetValue<string>() == _filterValue);

        Assert.That(independentCount, Is.EqualTo(filteredTotal),
            $"Filter reported {filteredTotal} users but {independentCount} of {users.Count} have {_filterKey} = {_filterValue}");
    }

    // ---------- Add user ----------

    [Given(@"^I have a new user with the following details$")]
    public void GivenIHaveANewUserWithTheFollowingDetails(Table table) =>
        _personal = ToFieldMap(table);

    [Given(@"^the new user has hair colour ""(.*)"" and hair type ""(.*)""$")]
    public void GivenTheNewUserHasHair(string colour, string type) =>
        _hair = new Hair(colour, type);

    [Given(@"^the new user lives at the following address$")]
    public void GivenTheNewUserLivesAt(Table table)
    {
        var a = ToFieldMap(table);
        _address = new UserAddress(
            a["Address"], a["City"], a["State"], a["StateCode"], a["PostalCode"],
            new Coordinates(
                double.Parse(a["Latitude"], CultureInfo.InvariantCulture),
                double.Parse(a["Longitude"], CultureInfo.InvariantCulture)),
            a["Country"]);
    }

    [When(@"^I submit the new user$")]
    public async Task WhenISubmitTheNewUser()
    {
        _submitted = new NewUserRequest(
            _personal["FirstName"],
            _personal["LastName"],
            int.Parse(_personal["Age"]),
            _personal["Gender"],
            _hair ?? throw new InvalidOperationException("Hair details were not provided"),
            _address ?? throw new InvalidOperationException("Address details were not provided"));

        state.LastResponse = await usersApi.AddAsync(_submitted);
    }

    [Then(@"^the response should contain a newly generated user id$")]
    public async Task ThenTheResponseShouldContainANewlyGeneratedUserId()
    {
        var newId = state.LastResponse.Json.Required("id").GetValue<int>();

        // The simulated id is "next in sequence", so it must sit beyond the existing dataset.
        var existing = await usersApi.GetAllAsync(select: "id");
        var existingTotal = existing.Json.Required("total").GetValue<int>();

        Assert.That(newId, Is.GreaterThan(existingTotal),
            $"Expected a new id beyond the {existingTotal} existing users, got {newId}");
    }

    [Then(@"^the created user in the response should match the submitted details$")]
    public void ThenTheCreatedUserShouldMatchTheSubmittedDetails()
    {
        var json = state.LastResponse.Json;
        var u = _submitted!;

        Assert.Multiple(() =>
        {
            AssertString(json, "firstName", u.FirstName);
            AssertString(json, "lastName", u.LastName);
            Assert.That(json.Required("age").GetValue<int>(), Is.EqualTo(u.Age), "age");
            AssertString(json, "gender", u.Gender);

            AssertString(json, "hair.color", u.Hair.Color);
            AssertString(json, "hair.type", u.Hair.Type);

            AssertString(json, "address.address", u.Address.Address);
            AssertString(json, "address.city", u.Address.City);
            AssertString(json, "address.state", u.Address.State);
            AssertString(json, "address.stateCode", u.Address.StateCode);
            AssertString(json, "address.postalCode", u.Address.PostalCode);
            AssertString(json, "address.country", u.Address.Country);
            Assert.That(json.Required("address.coordinates.lat").GetValue<double>(), Is.EqualTo(u.Address.Coordinates.Lat), "address.coordinates.lat");
            Assert.That(json.Required("address.coordinates.lng").GetValue<double>(), Is.EqualTo(u.Address.Coordinates.Lng), "address.coordinates.lng");
        });
    }

    private static void AssertString(JsonNode json, string path, string expected) =>
        Assert.That(json.Select(path)?.GetValue<string>(), Is.EqualTo(expected), path);

    private static Dictionary<string, string> ToFieldMap(Table table) =>
        table.Rows.ToDictionary(r => r["Field"], r => r["Value"]);
}
