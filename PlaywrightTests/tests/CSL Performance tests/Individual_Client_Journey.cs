using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]
public class CSL_Performance_Test_Individual_Client_Journey : BaseTest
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
    public async Task SuccessfulSubmitWithAllFieldsFilledNonISA()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.AddSingleRelationshipManagerPT();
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
        await _accountDetailsPage!.CreateInvestmentAccountAsync
        (
            "Trading",
            "Test Investment Account With Commission",
            "Discretionary",
            "Yes",
            "Capital Only",
            "EUR",
            "Local Currency",
            "Local Currency"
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

    [TestMethod]
    public async Task SuccessfulSubmitWithAllFieldsFilledWithISA()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.AddSingleRelationshipManagerPT();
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
        await _accountDetailsPage!.CreateNewISAAccountAsync
        (
            "ISA",
            "Test Investment Account With Commission",
            "Discretionary",
            "Yes"
        );
       
        await _reviewAndSubmitPage!.ReviewAndSubmitLink.ClickAsync();
        await _reviewAndSubmitPage!.SaveAsDraft();
        await Page.WaitForTimeoutAsync(2000);
        await _reviewAndSubmitPage.UploadDocument(@"testdata\JMeter Tutorial.pdf");
        await Page.WaitForTimeoutAsync(2000);
        await _reviewAndSubmitPage.SubmitButton.ClickAsync();
        await _reviewAndSubmitPage.ClickISAConfirmation();
        await _reviewAndSubmitPage.CAFAttestationCheckbox.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Client Updated Successfully")).ToBeVisibleAsync(new() { Timeout = 10000 });
    }
}