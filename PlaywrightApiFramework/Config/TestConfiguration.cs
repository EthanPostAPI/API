using Microsoft.Extensions.Configuration;

namespace PlaywrightApiFramework.Config;

public class TestConfiguration
{
    private readonly IConfiguration _config;

    public TestConfiguration()
    {
        _config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()   // env vars override appsettings
            .Build();
    }

    public string BaseUrl => _config["Api:BaseUrl"]
        ?? throw new InvalidOperationException("Api:BaseUrl is not configured.");

    public int TimeoutMs => int.TryParse(_config["Api:TimeoutMs"], out var t) ? t : 30_000;

    public string? BearerToken => _config["Auth:BearerToken"];
}
