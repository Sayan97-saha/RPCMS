using RPCMS.Automation.Tests.Configuration;
using RPCMS.Automation.Tests.Drivers;
using RPCMS.Automation.Tests.Pages;
using Reqnroll;

namespace RPCMS.Automation.Tests.StepDefinitions.UI;

[Binding]
public sealed class HomePageSteps
{
    private readonly HomePage _homePage;

    public HomePageSteps(ScenarioContext scenarioContext)
    {
        var page = scenarioContext.Get<PlaywrightDriver>(nameof(PlaywrightDriver)).Page
                   ?? throw new InvalidOperationException("Playwright page has not been initialized.");
        var uiSettings = SettingsLoader.Load().Ui;
        _homePage = new HomePage(page, uiSettings);
    }

    [Given("I open the home page")]
    public async Task GivenIOpenTheHomePage()
    {
        await _homePage.NavigateAsync().ConfigureAwait(false);
    }

    [Given("I open the home page at {string}")]
    public async Task GivenIOpenTheHomePageAt(string baseUrl)
    {
        await _homePage.NavigateAsync(baseUrl).ConfigureAwait(false);
    }

    [Then("the page title should contain {string}")]
    public async Task ThenThePageTitleShouldContain(string expectedTitlePart)
    {
        var actualTitle = await _homePage.GetTitleAsync().ConfigureAwait(false);
        StringAssert.Contains(actualTitle, expectedTitlePart);
    }
}
