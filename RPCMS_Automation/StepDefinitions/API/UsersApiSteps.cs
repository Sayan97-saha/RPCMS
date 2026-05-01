using System.Text.Json;
using RPCMS.Automation.Tests.Clients;
using RPCMS.Automation.Tests.Configuration;
using Reqnroll;
using RestSharp;

namespace RPCMS.Automation.Tests.StepDefinitions.API;

[Binding]
public sealed class UsersApiSteps
{
    private const string ApiResponseKey = "LastApiResponse";

    private readonly ScenarioContext _scenarioContext;
    private readonly RestClient _restClient;

    public UsersApiSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
        _restClient = ApiClientFactory.Create(SettingsLoader.Load().Api);
    }

    [When("I send a GET request to {string}")]
    public async Task WhenISendAGetRequestTo(string resource)
    {
        var request = new RestRequest(resource, Method.Get);
        var response = await _restClient.ExecuteAsync(request).ConfigureAwait(false);
        _scenarioContext.Set(response, ApiResponseKey);
    }

    [Then("the API response status code should be {int}")]
    public void ThenTheApiResponseStatusCodeShouldBe(int expectedStatusCode)
    {
        var response = _scenarioContext.Get<RestResponse>(ApiResponseKey);
        Assert.AreEqual(expectedStatusCode, (int)response.StatusCode);
    }

    [Then("the API response should contain a value for {string}")]
    public void ThenTheApiResponseShouldContainAValueFor(string propertyName)
    {
        var response = _scenarioContext.Get<RestResponse>(ApiResponseKey);
        Assert.IsFalse(string.IsNullOrWhiteSpace(response.Content), "API response content is empty.");
        using var jsonDocument = JsonDocument.Parse(response.Content!);

        Assert.IsTrue(
            jsonDocument.RootElement.TryGetProperty(propertyName, out var property),
            $"Property '{propertyName}' was not found in API response.");
        Assert.IsFalse(string.IsNullOrWhiteSpace(property.ToString()), $"Property '{propertyName}' is empty.");
    }
}
