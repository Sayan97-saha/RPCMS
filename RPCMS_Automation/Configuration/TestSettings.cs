namespace RPCMS.Automation.Tests.Configuration;

public sealed class TestSettings
{
    public UiSettings Ui { get; init; } = new();
    public ApiSettings Api { get; init; } = new();
    public DatabaseSettings Database { get; init; } = new();
}

public sealed class UiSettings
{
    public string BaseUrl { get; init; } = "https://playwright.dev";
    public string Browser { get; init; } = "chromium";
    public bool Headless { get; init; } = true;
    public int SlowMo { get; init; } = 0;
}

public sealed class ApiSettings
{
    public string BaseUrl { get; init; } = "https://jsonplaceholder.typicode.com";
}

public sealed class DatabaseSettings
{
    public string Provider { get; init; } = "SqlServer";
    public string ConnectionString { get; init; } = string.Empty;
}
