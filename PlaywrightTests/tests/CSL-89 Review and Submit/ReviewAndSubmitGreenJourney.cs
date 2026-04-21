using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]
public class CSL89_ReviewAndSubmitGreenJourney : BaseTest
{
    private ClientDetailsPage? _clientDetailsPage;
    private OnboardingPage? _onboardingPage;
    private ContactDetailsPage? _contactDetailsPage;
    private ReviewAndSubmitPage? _reviewAndSubmitPage;
    private TaxResidencyDetailsPage? _taxResidencyDetailsPage;
    private AccountDetailsPage? _accountDetailsPage;

    [TestInitialize]
    public async Task SetUp()
    {
        _clientDetailsPage = new ClientDetailsPage(Page);
        _onboardingPage = new OnboardingPage(Page);
        _contactDetailsPage = new ContactDetailsPage(Page);
        _taxResidencyDetailsPage = new TaxResidencyDetailsPage(Page);
        _reviewAndSubmitPage = new ReviewAndSubmitPage(Page);
        _accountDetailsPage = new AccountDetailsPage(Page);
    }

    [TestMethod]
    public async Task SuccessfulSubmitWithAllFieldsFilled()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.Next.ClickAsync();
        await _contactDetailsPage!.FillContactDetailsWithResidentialAddressGeneric();
        await _contactDetailsPage!.Next.ClickAsync();
        await _taxResidencyDetailsPage!.AddNewTaxResidency();
        await _taxResidencyDetailsPage!.AddNewTaxResidencyDetails
        (
            "United Kingdom",
            "2020-01-01",
            "Ireland",
            24,
            "April"
        );
        await _taxResidencyDetailsPage!.Next.ClickAsync();
        await _reviewAndSubmitPage!.ReviewAndSubmitLink.ClickAsync();
        await _reviewAndSubmitPage.SubmitButton.ClickAsync();
        await _reviewAndSubmitPage.CAFAttestationCheckbox.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Client Created Successfully")).ToBeVisibleAsync();
    }
}