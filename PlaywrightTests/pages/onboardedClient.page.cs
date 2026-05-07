using Microsoft.Playwright;

namespace PlaywrightTests.Pages;

public class OnboardedClientPage
{
    private readonly IPage _page;

    public OnboardedClientPage(IPage page)
    {
        _page = page;
    }

    //selectors

    public ILocator OnboardedClientTab => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "filter by Onboarded clients" });
    public ILocator SearchForClients => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Textbox, new() { Name = "Search for clients" });
    public ILocator AddAccountButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Add Account too: Mr Account" });
    public ILocator NewAccountButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = " Investment account" });

    //methods

    public async Task ClickOnboardedClientTabAsync()
    {
        await OnboardedClientTab.ClickAsync();
    }

    public async Task SearchForClientAsync(string clientName)
    {
        await SearchForClients.FillAsync(clientName);
    }

    public async Task ClickAddAccountButtonAsync()
    {
        await AddAccountButton.ClickAsync();
    }

    public async Task ClickNewAccountButtonAsync()
    {
        await NewAccountButton.ClickAsync();
    }

};
