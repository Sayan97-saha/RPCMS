using Microsoft.Playwright;
using RPCMS.Automation.Tests.Configuration;

namespace RPCMS.Automation.Tests.Pages;

public sealed class HomePage
{
    private readonly IPage _page;
    private readonly UiSettings _uiSettings;

    public HomePage(IPage page, UiSettings uiSettings)
    {
        _page = page;
        _uiSettings = uiSettings;
    }

    public async Task NavigateAsync()
    {
        await _page.GotoAsync(_uiSettings.BaseUrl).ConfigureAwait(false);
    }

    public async Task NavigateAsync(string url)
    {
        await _page.GotoAsync(url).ConfigureAwait(false);
    }

    public async Task<string> GetTitleAsync()
    {
        return await _page.TitleAsync().ConfigureAwait(false);
    }
}
