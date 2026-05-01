using RPCMS.Automation.Tests.Clients;
using RPCMS.Automation.Tests.Configuration;
using Reqnroll;

namespace RPCMS.Automation.Tests.StepDefinitions.Database;

[Binding]
public sealed class DatabaseSteps
{
    private const string DbScalarResultKey = "LastDbScalarResult";

    private readonly ScenarioContext _scenarioContext;
    private readonly DatabaseClient _databaseClient;

    public DatabaseSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
        _databaseClient = new DatabaseClient(SettingsLoader.Load().Database);
    }

    [When("I execute the scalar query {string}")]
    public async Task WhenIExecuteTheScalarQuery(string sql)
    {
        var value = await _databaseClient.ExecuteScalarAsync(sql).ConfigureAwait(false);
        _scenarioContext.Set(value, DbScalarResultKey);
    }

    [Then("the scalar result should be {int}")]
    public void ThenTheScalarResultShouldBe(int expectedResult)
    {
        var actualValue = _scenarioContext.Get<object>(DbScalarResultKey);
        Assert.AreEqual(expectedResult, Convert.ToInt32(actualValue));
    }
}
