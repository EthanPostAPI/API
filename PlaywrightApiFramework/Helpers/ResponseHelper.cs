using Microsoft.Playwright;
using NUnit.Framework;

namespace PlaywrightApiFramework.Helpers;

public static class ResponseHelper
{
    /// <summary>Assert status and return the response for chaining.</summary>
    public static IAPIResponse ShouldHaveStatus(this IAPIResponse response, int expected)
    {
        Assert.That(response.Status, Is.EqualTo(expected),
            $"Expected HTTP {expected} but got {response.Status}.\nURL: {response.Url}");
        return response;
    }

    /// <summary>Assert 2xx success range.</summary>
    public static IAPIResponse ShouldBeSuccessful(this IAPIResponse response)
    {
        Assert.That(response.Ok, Is.True,
            $"Expected a 2xx response but got {response.Status}.\nURL: {response.Url}");
        return response;
    }

    /// <summary>Assert a specific header value is present.</summary>
    public static IAPIResponse ShouldHaveHeader(this IAPIResponse response, string name, string expectedValue)
    {
        var headers = response.HeadersArray();
        var match   = headers.FirstOrDefault(h => h.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        Assert.That(match, Is.Not.Null, $"Header '{name}' not found in response.");
        Assert.That(match!.Value, Does.Contain(expectedValue),
            $"Header '{name}' expected to contain '{expectedValue}' but was '{match.Value}'.");

        return response;
    }
}
