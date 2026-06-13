# Playwright / C# API Testing Framework

A lightweight API test framework built on [Playwright for .NET](https://playwright.dev/dotnet/) and NUnit, targeting **net8.0**.

## Project structure

```
PlaywrightApiFramework/
├── PlaywrightApiFramework.csproj
├── appsettings.json          ← base URL, timeout, auth token
├── Config/
│   └── TestConfiguration.cs  ← reads appsettings + env vars
├── Clients/
│   └── ApiClient.cs          ← GET/POST/PUT/PATCH/DELETE wrappers
├── Helpers/
│   └── ResponseHelper.cs     ← fluent assertion extensions
├── Models/
│   ├── User.cs
│   └── Post.cs
└── Tests/
    ├── BaseTest.cs            ← Playwright + ApiClient lifecycle
    ├── UsersTests.cs
    └── PostsTests.cs
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- PowerShell or bash

## Setup

```bash
# 1. Restore NuGet packages
dotnet restore

# 2. Install Playwright browsers (only needed once)
dotnet build
pwsh bin/Debug/net8.0/playwright.ps1 install chromium
```

## Configuration

Edit `appsettings.json` to point at your API:

```json
{
  "Api": {
    "BaseUrl": "https://your-api.example.com",
    "TimeoutMs": 30000
  },
  "Auth": {
    "BearerToken": "your-token-here"
  }
}
```

Environment variables override `appsettings.json` at runtime:

```bash
export Api__BaseUrl=https://staging.example.com
export Auth__BearerToken=my-secret-token
```

## Running tests

```bash
# All tests
dotnet test

# Filter by category
dotnet test --filter "Category=Users"
dotnet test --filter "Category=Posts"

# Specific test method
dotnet test --filter "FullyQualifiedName~GetUserById"

# With verbose output
dotnet test --logger "console;verbosity=detailed"
```

## Adding new tests

1. Create a model in `Models/` (use `[JsonProperty]` for JSON mapping).
2. Create a test class that extends `BaseTest`.
3. Use `Api.GetAsync`, `Api.PostAsync`, etc. — all return `IAPIResponse`.
4. Chain `.ShouldHaveStatus(200)` and `.ShouldBeSuccessful()` from `ResponseHelper`.
5. Deserialize with `ApiClient.DeserializeAsync<T>(response)`.

```csharp
[Test]
public async Task MyTest()
{
    var response = await Api.GetAsync("/my-endpoint");

    response.ShouldHaveStatus(200);

    var data = await ApiClient.DeserializeAsync<MyModel>(response);
    Assert.That(data.Id, Is.GreaterThan(0));
}
```

## Auth

Set `Auth:BearerToken` in `appsettings.json` or via the `Auth__BearerToken` environment variable.  
The `ApiClient` automatically adds `Authorization: Bearer <token>` to every request when the value is non-empty.
