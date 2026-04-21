using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]

public class CSL18_SelectIndividualClient : BaseTest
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
    public async Task SelectIndividualClientType()
    {
        //Fill in Client Details Page
        await _clientDetailsPage!.GoToWebsite();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.SelectIndividualClient();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Heading, new() { Name = " Client details" }).Locator("span")).ToBeVisibleAsync();
    }
}