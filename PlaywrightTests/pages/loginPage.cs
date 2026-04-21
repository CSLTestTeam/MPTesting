using Microsoft.Playwright;
using DotNetEnv;
namespace PlaywrightTests.Pages;


public class loginPage 
{
    private readonly IPage _page;
    private readonly string _loginUrl;

    public loginPage(IPage page)
    {
        _page = page;
        _loginUrl = Env.GetString("LoginURL") ?? throw new InvalidOperationException("LoginURL not set in .env file.");
    }
    //Selectors
    public ILocator Username => _page.Locator("#UserName");
    public ILocator Password => _page.Locator("#Password");
    public ILocator Login => _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
    public ILocator AppTabButton => _page.GetByRole(AriaRole.Button, new() { Name = "Client Onboarding" });

    //Methods
    public async Task LoginToMultrees(string username, string password)
    {
        await _page.GotoAsync(_loginUrl);
        await Username.FillAsync(username);
        await Password.FillAsync(password);
        await Login.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle); 
        await AppTabButton.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
}