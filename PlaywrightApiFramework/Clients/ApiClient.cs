using Microsoft.Playwright;
using Newtonsoft.Json;
using PlaywrightApiFramework.Config;

namespace PlaywrightApiFramework.Clients;

/// <summary>
/// Thin wrapper around Playwright's IAPIRequestContext.
/// One instance per test class (created in BaseTest).
/// </summary>
public class ApiClient : IAsyncDisposable
{
    private readonly IAPIRequestContext _ctx;

    private ApiClient(IAPIRequestContext ctx) => _ctx = ctx;

    // -------------------------------------------------------------------------
    // Factory
    // -------------------------------------------------------------------------

    public static async Task<ApiClient> CreateAsync(IPlaywright playwright, TestConfiguration config)
    {
        var headers = new Dictionary<string, string>
        {
            ["Accept"]       = "application/json",
            ["Content-Type"] = "application/json"
        };

        if (!string.IsNullOrWhiteSpace(config.BearerToken))
            headers["Authorization"] = $"Bearer {config.BearerToken}";

        var ctx = await playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL        = config.BaseUrl,
            Timeout        = config.TimeoutMs,
            ExtraHTTPHeaders = headers
        });

        return new ApiClient(ctx);
    }

    // -------------------------------------------------------------------------
    // HTTP verbs
    // -------------------------------------------------------------------------

    public Task<IAPIResponse> GetAsync(string path, Dictionary<string, object>? queryParams = null)
        => _ctx.GetAsync(path, new() { Params = queryParams });

    public Task<IAPIResponse> PostAsync<T>(string path, T body)
        => _ctx.PostAsync(path, new() { DataObject = body });

    public Task<IAPIResponse> PutAsync<T>(string path, T body)
        => _ctx.PutAsync(path, new() { DataObject = body });

    public Task<IAPIResponse> PatchAsync<T>(string path, T body)
        => _ctx.PatchAsync(path, new() { DataObject = body });

    public Task<IAPIResponse> DeleteAsync(string path)
        => _ctx.DeleteAsync(path);

    // -------------------------------------------------------------------------
    // Deserialization helper
    // -------------------------------------------------------------------------

    public static async Task<T> DeserializeAsync<T>(IAPIResponse response)
    {
        var json = await response.TextAsync();
        return JsonConvert.DeserializeObject<T>(json)
            ?? throw new InvalidOperationException($"Failed to deserialize response to {typeof(T).Name}.\nBody: {json}");
    }

    public ValueTask DisposeAsync() => _ctx.DisposeAsync();
}
