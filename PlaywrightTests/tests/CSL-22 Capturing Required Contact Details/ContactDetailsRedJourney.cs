using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;
using static PlaywrightTests.Helpers.ValidationMessageHelpers;

namespace PlaywrightTests;

[TestClass]
public class CSL22_ContactDetailsRedJourney : BaseTest
{
    private ClientDetailsPage? _clientDetailsPage;
    private OnboardingPage? _onboardingPage;
    private ContactDetailsPage? _contactDetailsPage;

    [TestInitialize]
    public async Task SetUp()
    {
        _clientDetailsPage = new ClientDetailsPage(Page);
        _onboardingPage = new OnboardingPage(Page);
        _contactDetailsPage = new ContactDetailsPage(Page);
    }

    [TestMethod]
    public async Task ContactDetailsEmptyInputs()
    {
        await _clientDetailsPage!.GoToWebsite();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage.IndividualButton.ClickAsync();
        //Fill in Client Details Page
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.Next.ClickAsync();
        await _contactDetailsPage!.ClickPostalSameAsResidentialCheckbox();
        //Fill Leave page empty
        await _clientDetailsPage!.Next.ClickAsync();
        await _clientDetailsPage!.Previous.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("address type")).First).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("address line 1")).First).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("country")).First).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("address type")).Nth(1)).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("address line 1")).Nth(1)).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredText("country")).Nth(1)).ToBeVisibleAsync();

    }

    [TestMethod]

    public async Task ContactDetailsInvalidInputs()
    {

        await _clientDetailsPage!.GoToWebsite();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage!.IndividualButton.ClickAsync();
        //Fill in Client Details Page
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.Next.ClickAsync();
        await _contactDetailsPage!.EnterPostalAddressLine1("Over200charactersssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssss");
        await _contactDetailsPage!.ClickOffPage();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRangeText("address line 1", minLength: 1, maxLength: 200)).First).ToBeVisibleAsync();
        await _contactDetailsPage.EnterPostalAddressLine2("Over200charactersssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssss");
        await _contactDetailsPage.ClickOffPage();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRangeText("address line 2", minLength: 1, maxLength: 200)).First).ToBeVisibleAsync();
        await _contactDetailsPage.EnterPostalAddressLine3("Over200charactersssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssss");
        await _contactDetailsPage.ClickOffPage();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRangeText("address line 3", minLength: 1, maxLength: 200)).First).ToBeVisibleAsync();
        await _contactDetailsPage.EnterPostalAddressCityTown("Over30Characterssssssssssssssss");
        await _contactDetailsPage.ClickOffPage();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRangeText("city/town", minLength: 1, maxLength: 30)).First).ToBeVisibleAsync();
        await _contactDetailsPage.EnterPostalAddressCounty("Over30Characterssssssssssssssss");
        await _contactDetailsPage.ClickOffPage();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRangeText("county", minLength: 1, maxLength: 30)).First).ToBeVisibleAsync();
        await _contactDetailsPage.EnterPostalAddressPostcode("Over20Characterssssss");
        await _contactDetailsPage.ClickOffPage();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRangeText("postcode", minLength: 1, maxLength: 20)).First).ToBeVisibleAsync();
        await _contactDetailsPage.EnterEmail("Over500Charactersssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssss");
        await _contactDetailsPage.ClickOffPage();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRangeText("email address", minLength: 1, maxLength: 500)).Nth(0)).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedInvalidText("email address")).Nth(1)).ToBeVisibleAsync();
        await _contactDetailsPage.EnterInternationalCode("20000000000000000000s");
        await _contactDetailsPage.ClickOffPage();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRangeText("international dialing code", minLength: 1, maxLength: 20)).Nth(0)).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedInvalidText("international dialing code")).Nth(1)).ToBeVisibleAsync();
        await _contactDetailsPage.EnterAreaCode("20000000000000000000s");
        await _contactDetailsPage.ClickOffPage();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRangeText("area code", minLength: 1, maxLength: 20)).Nth(0)).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedInvalidText("area code")).Nth(1)).ToBeVisibleAsync();
        await _contactDetailsPage.EnterPhoneNumber("20000000000000000000s");
        await _contactDetailsPage.ClickOffPage();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRangeText("phone number", minLength: 1, maxLength: 20)).Nth(0)).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedInvalidText("phone number")).Nth(1)).ToBeVisibleAsync();
    }


    [TestMethod]
    public async Task ContactDetailsPhoneNumberValidation()

    {
        await _clientDetailsPage!.GoToWebsite();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage!.IndividualButton.ClickAsync();
        await _clientDetailsPage!.Next.ClickAsync();
        await _contactDetailsPage!.EnterInternationalCode("20");
        await _contactDetailsPage!.BlurActiveElement();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredIfAnyText("phone number type"))).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredIfAnyText("phone number"))).ToBeVisibleAsync();
        await _contactDetailsPage.InternationalCode.ClearAsync();
        await _contactDetailsPage.EnterAreaCode("7890123456");
        await _contactDetailsPage.BlurActiveElement();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredIfAnyText("phone number type"))).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredIfAnyText("international dialing code"))).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredIfAnyText("phone number"))).ToBeVisibleAsync();
        await _contactDetailsPage.AreaCode.ClearAsync();
        await _contactDetailsPage.EnterPhoneNumber("7890123456");
        await _contactDetailsPage.BlurActiveElement();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredIfAnyText("phone number type"))).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredIfAnyText("international dialing code"))).ToBeVisibleAsync();
        await _contactDetailsPage.PhoneNumber.ClearAsync();
        await _contactDetailsPage.SelectPhoneType("Mobile");
        await _contactDetailsPage.BlurActiveElement();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredIfAnyText("international dialing code"))).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(getExpectedRequiredIfAnyText("phone number"))).ToBeVisibleAsync();
    }
}