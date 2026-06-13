using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightApiFramework.Clients;
using PlaywrightApiFramework.Config;

namespace PlaywrightApiFramework.Tests;

[TestFixture]
public abstract class BaseTest
{
    protected IPlaywright Playwright { get; private set; } = null!;
    protected ApiClient Api          { get; private set; } = null!;
    protected TestConfiguration Config { get; private set; } = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUpAsync()
    {
        Config     = new TestConfiguration();
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        Api        = await ApiClient.CreateAsync(Playwright, Config);
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDownAsync()
    {
        await Api.DisposeAsync();
        Playwright.Dispose();
    }
}
