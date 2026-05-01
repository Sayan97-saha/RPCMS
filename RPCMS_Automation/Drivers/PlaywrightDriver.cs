using Microsoft.Playwright;
using RPCMS.Automation.Tests.Configuration;

namespace RPCMS.Automation.Tests.Drivers;

public sealed class PlaywrightDriver : IAsyncDisposable
{
    private readonly UiSettings _uiSettings;
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public PlaywrightDriver(UiSettings uiSettings)
    {
        _uiSettings = uiSettings;
    }

    public IBrowserContext? BrowserContext { get; private set; }
    public IPage? Page { get; private set; }

    public async Task InitializeAsync()
    {
        _playwright = await Microsoft.Playwright.Playwright.CreateAsync().ConfigureAwait(false);

        _browser = _uiSettings.Browser.ToLowerInvariant() switch
        {
            "firefox" => await _playwright.Firefox.LaunchAsync(BuildBrowserOptions()).ConfigureAwait(false),
            "webkit" => await _playwright.Webkit.LaunchAsync(BuildBrowserOptions()).ConfigureAwait(false),
            _ => await _playwright.Chromium.LaunchAsync(BuildBrowserOptions()).ConfigureAwait(false)
        };

        BrowserContext = await _browser.NewContextAsync().ConfigureAwait(false);
        Page = await BrowserContext.NewPageAsync().ConfigureAwait(false);
    }

    public async ValueTask DisposeAsync()
    {
        if (BrowserContext is not null)
        {
            await BrowserContext.CloseAsync().ConfigureAwait(false);
        }

        if (_browser is not null)
        {
            await _browser.CloseAsync().ConfigureAwait(false);
        }

        _playwright?.Dispose();
    }

    private BrowserTypeLaunchOptions BuildBrowserOptions()
    {
        return new BrowserTypeLaunchOptions
        {
            Headless = _uiSettings.Headless,
            SlowMo = _uiSettings.SlowMo
        };
    }
}
