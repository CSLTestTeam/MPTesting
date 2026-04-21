using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;
using static PlaywrightTests.Helpers.ValidationMessageHelpers;

namespace PlaywrightTests;

[TestClass]
public class CSL20_ClientIdentifierRedJourney : BaseTest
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
    public async Task ClientIdentifierEmptyInputs()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage.AddClientIdentifierButton.ClickAsync();
        await _clientDetailsPage.CreateClientIdentifierButton.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("client identifier type"))).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("client identifier value"))).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ClientIdentifierInvalidInputs()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage.AddClientIdentifierButton.ClickAsync();
        await _clientDetailsPage.EnterClientIdentifierValue("Over50characterssssssssssssssssssssssssssssssssssss");
        await _clientDetailsPage.CreateClientIdentifierButton.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRangeText("client identifier value", minLength: 1, maxLength: 50))).ToBeVisibleAsync();
    }
}