using Microsoft.Playwright;

namespace PlaywrightTests.Pages;

public class OnboardingPage(IPage page)
{
    private readonly IPage _page = page;

    //Selectors
    public ILocator AddClientButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Add Client " });

    public ILocator IndividualButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Menuitem, new() { Name = "Individual" });

    public ILocator EntityButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Menuitem, new() { Name = "Entity" });

    public async Task SelectIndividualClient() 
    {
       
        await AddClientButton.ClickAsync();
        await IndividualButton.ClickAsync();
        
    }

    public async Task SelectEntityClient() 
    {
        await AddClientButton.ClickAsync();
        await EntityButton.ClickAsync();
    }

    public ILocator ClientSearchInput => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByPlaceholder("Search");

    public async Task SearchForExistingClientAsync(string clientName)
    {
        await ClientSearchInput.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await ClientSearchInput.FillAsync(clientName);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = clientName }).ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
}