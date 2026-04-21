using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]
public class CSL124_CapturingHighRiskAndPEPGreenJourney : BaseTest
{
    private ClientDetailsPage? _clientDetailsPage;
    private OnboardingPage? _onboardingPage;
    private ContactDetailsPage? _contactDetailsPage;
    private ReviewAndSubmitPage? _reviewAndSubmitPage;
    private TaxResidencyDetailsPage? _taxResidencyDetailsPage;

    [TestInitialize]
    public async Task SetUp()
    {
        _clientDetailsPage = new ClientDetailsPage(Page);
        _onboardingPage = new OnboardingPage(Page);
        _contactDetailsPage = new ContactDetailsPage(Page);
        _reviewAndSubmitPage = new ReviewAndSubmitPage(Page);
        _taxResidencyDetailsPage = new TaxResidencyDetailsPage(Page);
    }

    [TestMethod]
    public async Task HighRiskYesPEPNo()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage.FillClientDetailsGeneric();
        await _clientDetailsPage.SelectHighRiskClient("Yes");
        await _clientDetailsPage.SelectPoliticallyExposed("No");
        await _clientDetailsPage.DueDiligenceCheckbox.ClickAsync();
        await _clientDetailsPage.EnterSignOffDate("2023-10-10");
        await _clientDetailsPage.Next.ClickAsync();
        await _contactDetailsPage!.FillContactDetailsWithResidentialAddressGeneric();
        await _clientDetailsPage!.ClickTaxResidencyDetailsTab();
        await _taxResidencyDetailsPage!.AddNewTaxResidency();
        await _taxResidencyDetailsPage!.TaxResidencyGreenJourneyCreate();
        await _reviewAndSubmitPage!.ReviewAndSubmitLink.ClickAsync();
        await _reviewAndSubmitPage.SubmitButton.ClickAsync();
        await _reviewAndSubmitPage.CAFAttestationCheckbox.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Client Created Successfully")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task HighRiskNoPEPYes()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.SelectHighRiskClient("No");
        await _clientDetailsPage!.SelectPoliticallyExposed("Yes");
        await _clientDetailsPage!.DueDiligenceCheckbox.ClickAsync();
        await _clientDetailsPage!.EnterSignOffDate("2023-10-10");
        await _clientDetailsPage!.Next.ClickAsync();
        await _contactDetailsPage!.FillContactDetailsWithResidentialAddressGeneric();
        await _clientDetailsPage!.ClickTaxResidencyDetailsTab();
        await _taxResidencyDetailsPage!.AddNewTaxResidency();
        await _taxResidencyDetailsPage!.TaxResidencyGreenJourneyCreate();
        await _reviewAndSubmitPage!.ReviewAndSubmitLink.ClickAsync();
        await _reviewAndSubmitPage!.SubmitButton.ClickAsync();
        await _reviewAndSubmitPage!.CAFAttestationCheckbox.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Client Created Successfully")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task HighRiskYesPEPYes()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.SelectHighRiskClient("Yes");
        await _clientDetailsPage!.SelectPoliticallyExposed("Yes");
        await _clientDetailsPage!.DueDiligenceCheckbox.ClickAsync();
        await _clientDetailsPage.EnterSignOffDate("2023-10-10");
        await _clientDetailsPage.Next.ClickAsync();
        await _contactDetailsPage!.FillContactDetailsWithResidentialAddressGeneric();
        await _clientDetailsPage!.ClickTaxResidencyDetailsTab();
        await _taxResidencyDetailsPage!.AddNewTaxResidency();
        await _taxResidencyDetailsPage!.TaxResidencyGreenJourneyCreate();
        await _reviewAndSubmitPage!.ReviewAndSubmitLink.ClickAsync();
        await _reviewAndSubmitPage.SubmitButton.ClickAsync();
        await _reviewAndSubmitPage.CAFAttestationCheckbox.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Client Created Successfully")).ToBeVisibleAsync();

    }

    [TestMethod]
    public async Task SaveAsDraftWithoutCheckbox()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.SelectHighRiskClient("Yes");
        await _clientDetailsPage!.SelectPoliticallyExposed("Yes");
        await Expect(_clientDetailsPage!.DueDiligenceCheckbox).Not.ToBeCheckedAsync();
        await _clientDetailsPage!.SaveAsDraftButton.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Client created successfully")).ToBeVisibleAsync();
    }
}