using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;
using static PlaywrightTests.Helpers.ValidationMessageHelpers;

namespace PlaywrightTests;

[TestClass]
public class CSL19_ClientDetailsRetryJourney : BaseTest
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
    public async Task ClientDetailsRetryAfterFailure()
    {
        //Fill in Client Details Page
        await _clientDetailsPage!.GoToWebsite();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage.IndividualButton.ClickAsync();
        await _clientDetailsPage.Next.ClickAsync();
        await _clientDetailsPage.Previous.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("individual type"))).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("first name"))).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("last name"))).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("country of birth"))).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("country of nationality"))).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("date of birth"))).ToBeVisibleAsync();
        await _clientDetailsPage.FillClientDetailsGeneric();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("individual type"))).Not.ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("first name"))).Not.ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("last name"))).Not.ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("country of birth"))).Not.ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("country of nationality"))).Not.ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("date of birth"))).Not.ToBeVisibleAsync();
    }
}