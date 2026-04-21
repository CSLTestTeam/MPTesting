using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]

public class CSL18_SelectEntityClient : BaseTest
{
    private ClientDetailsPage? _clientDetailsPage;
    private OnboardingPage? _onboardingPage;


    [TestInitialize]
    public async Task SetUp()
    {

        _clientDetailsPage = new ClientDetailsPage(Page);
        _onboardingPage = new OnboardingPage(Page);
    }


    [TestMethod]

    public async Task SelectEntityClientType()
    {
        await _clientDetailsPage!.GoToWebsite();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage!.EntityButton.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Client details - Entity")).ToBeVisibleAsync();
    }
}