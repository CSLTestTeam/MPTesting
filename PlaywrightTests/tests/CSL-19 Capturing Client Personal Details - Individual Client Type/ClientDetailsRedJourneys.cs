using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;
using static PlaywrightTests.Helpers.ValidationMessageHelpers;

namespace PlaywrightTests;

[TestClass]
public class CSL19_ClientDetailsRedJourney : BaseTest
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

    public async Task ClientDetailsEmptyInputs()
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
    }


    [TestMethod]

    public async Task ClientDetailsWithInvalidInputs()
    {
        //Fill in Client Details Page
        //Clicking off page between each field entry to trigger validation
        await _clientDetailsPage!.GoToWebsite();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage!.IndividualButton.ClickAsync();
        await _clientDetailsPage.EnterFirstNameAsync("FirstNameOver50000000000000000000000000000000000000");
        await _clientDetailsPage.ClickOffPage();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRangeText("first name", minLength: 1, maxLength: 50))).ToBeVisibleAsync();
        await _clientDetailsPage.EnterLastNameAsync("LastNameOver500000000000000000000000000000000000000");
        await _clientDetailsPage.ClickOffPage();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRangeText("last name", minLength: 1, maxLength: 50))).ToBeVisibleAsync();
        await _clientDetailsPage.EnterDateOfBirth(_clientDetailsPage.GetFutureDate(1));
        await _clientDetailsPage.ClickOffPage();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("The date of birth field must be a date in the past.")).ToBeVisibleAsync();
    }
}
