using RPCMS.Automation.Tests.Configuration;
using RPCMS.Automation.Tests.Drivers;
using Reqnroll;

namespace RPCMS.Automation.Tests.Hooks;

[Binding]
public sealed class GlobalHooks
{
    private readonly ScenarioContext _scenarioContext;

    public GlobalHooks(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    [BeforeScenario("@ui", Order = 10)]
    public async Task StartUiScenarioAsync()
    {
        var uiSettings = SettingsLoader.Load().Ui;
        var driver = new PlaywrightDriver(uiSettings);
        await driver.InitializeAsync().ConfigureAwait(false);
        _scenarioContext.Set(driver, nameof(PlaywrightDriver));
    }

    [AfterScenario("@ui", Order = 100)]
    public async Task CleanupUiScenarioAsync()
    {
        if (_scenarioContext.TryGetValue(nameof(PlaywrightDriver), out PlaywrightDriver? driver))
        {
            await driver!.DisposeAsync().ConfigureAwait(false);
        }
    }

    [AfterScenario(Order = 200)]
    public void RecordScenarioOutcome()
    {
        if (_scenarioContext.TestError is not null)
        {
            Console.WriteLine($"Scenario failed: {_scenarioContext.ScenarioInfo.Title}");
            Console.WriteLine(_scenarioContext.TestError);
        }
    }
}
