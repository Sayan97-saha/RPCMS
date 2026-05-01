using Microsoft.Extensions.Configuration;

namespace RPCMS.Automation.Tests.Configuration;

public static class SettingsLoader
{
    public static TestSettings Load()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        return configuration.Get<TestSettings>() ?? new TestSettings();
    }
}
