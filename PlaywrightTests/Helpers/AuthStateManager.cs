using Microsoft.Playwright;
using DotNetEnv;
using PlaywrightTests.Pages;

namespace PlaywrightTests.Helpers;

/// <summary>
/// Manages a single shared authentication state across the test suite.
/// Call InitializeAsync() once in AssemblyInitialize; thereafter any test
/// can create a pre-authenticated browser context via StorageStatePath.
/// </summary>
public static class AuthStateManager
{
    public static readonly string StorageStatePath =
        Path.Combine(AppContext.BaseDirectory, "auth_state.json");

    public static async Task InitializeAsync()
    {
        using var playwright = await Playwright.CreateAsync();

        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        });

        var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();

        var login = new loginPage(page);
        await login.LoginToMultrees(
            Env.GetString("DASubmitter"),
            Env.GetString("DAS_PASSWORD"));

        // Persist cookies + localStorage so every test can reuse this session
        await context.StorageStateAsync(new() { Path = StorageStatePath });

        await context.CloseAsync();
    }
}
