using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]
public class CSL_EntityJourney : BaseTest
{
    private EntityDetailsPage? _entityDetailsPage;
    private OnboardingPage? _onboardingPage;
    private ClientDetailsPage? _clientDetailsPage;
    private TaxResidencyDetailsPage? _taxResidencyDetailsPage;
    private ContactDetailsPage? _contactDetailsPage;
    private AccountDetailsPage? _accountDetailsPage;
    private ReviewAndSubmitPage? _reviewAndSubmitPage;
    private RegulatoryClassificationPage? _regulatoryClassificationPage;


    [TestInitialize]
    public async Task SetUp()
    {
        _entityDetailsPage = new EntityDetailsPage(Page);
        _onboardingPage = new OnboardingPage(Page);
        _clientDetailsPage = new ClientDetailsPage(Page);
        _taxResidencyDetailsPage = new TaxResidencyDetailsPage(Page);
        _contactDetailsPage = new ContactDetailsPage(Page);
        _accountDetailsPage = new AccountDetailsPage(Page);
        _reviewAndSubmitPage = new ReviewAndSubmitPage(Page);
        _regulatoryClassificationPage = new RegulatoryClassificationPage(Page);
    }

    [TestMethod]

    public async Task NewEntityGreenJourney()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage.EntityButton.ClickAsync();
        await _entityDetailsPage!.EntityDetailsGreenJourneyPT();
        await _clientDetailsPage!.AddSingleRelationshipManagerPT();
        await _clientDetailsPage!.Next.ClickAsync();
        await _contactDetailsPage!.FillContactDetailsWithResidentialAddressGenericEntityPT();
        await _contactDetailsPage!.Next.ClickAsync();
        await Page.WaitForTimeoutAsync(500);
        await _entityDetailsPage!.AddNewEntityTaxResidencyDetails
        (
            "United Kingdom",
            "2020-01-01",
            "Ireland",
            24,
            "April"
        );
        await _taxResidencyDetailsPage!.Next.ClickAsync();
        await _accountDetailsPage!.CreateInvestmentAccountAsync
        (
            "Trading",
            "Test Entity Account With Commission",
            "Discretionary",
            "Yes",
            "Capital Only",
            "EUR",
            "Local Currency",
            "Local Currency"
        );
        await _regulatoryClassificationPage!.RegulatoryClassificationTab.ClickAsync();
        await _regulatoryClassificationPage!.AddRegulatoryClassificationNoFATCA
        (
            "Passive Non-Financial Entity (NFE)",
            "No",
            "No",
            "No",
            "No"
        );
        await _reviewAndSubmitPage!.ReviewAndSubmitLink.ClickAsync();
        await _reviewAndSubmitPage!.SaveAsDraft();
        await Page.WaitForTimeoutAsync(2000);
        await _reviewAndSubmitPage.UploadDocument(@"testdata\JMeter Tutorial.pdf");
        await Page.WaitForTimeoutAsync(2000);
        await _reviewAndSubmitPage.SubmitButton.ClickAsync();
        await _reviewAndSubmitPage.CAFAttestationCheckbox.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Client Updated Successfully")).ToBeVisibleAsync(new() { Timeout = 10000 });
    }
}