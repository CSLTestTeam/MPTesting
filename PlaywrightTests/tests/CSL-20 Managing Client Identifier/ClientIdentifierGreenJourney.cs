using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]
public class CSL20_ClientIdentifierGreenJourney : BaseTest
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
    public async Task ClientIdentifierValidInputs()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.AddClientIdentifierButton.ClickAsync();
        await Page.WaitForTimeoutAsync(500); // Wait for the client identifier form to appear
        await _clientDetailsPage!.SelectClientIdentifierType("TIN");
        await _clientDetailsPage!.EnterClientIdentifierValue("123-45-6789");
        await _clientDetailsPage!.CreateClientIdentifierButton.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("p:has-text('TIN')")).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("123-45-6789")).ToBeVisibleAsync();
    }
}