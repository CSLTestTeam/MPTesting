using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;
using DotNetEnv;

namespace PlaywrightTests;

[TestClass]
public class Adding_New_Investment_Account : BaseTest
{
    private ClientDetailsPage? _clientDetailsPage;
    private OnboardingPage? _onboardingPage;
    private ContactDetailsPage? _contactDetailsPage;
    private ReviewAndSubmitPage? _reviewAndSubmitPage;
    private TaxResidencyDetailsPage? _taxResidencyDetailsPage;
    private AccountDetailsPage? _accountDetailsPage;
    private loginPage? _loginPage;

    [TestInitialize]
    public async Task SetUp()
    {
        _clientDetailsPage = new ClientDetailsPage(Page);
        _onboardingPage = new OnboardingPage(Page);
        _contactDetailsPage = new ContactDetailsPage(Page);
        _taxResidencyDetailsPage = new TaxResidencyDetailsPage(Page);
        _reviewAndSubmitPage = new ReviewAndSubmitPage(Page);
        _accountDetailsPage = new AccountDetailsPage(Page);
        _loginPage = new loginPage(Page);
    }

    [TestMethod]
    public async Task AddingNewInvestmentAccount()
    {
        // --- Step 1: Onboard a new individual client as DASubmitter ---
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();

        // Capture the client name generated during FillClientDetailsGeneric
        var firstName = await _clientDetailsPage.FirstName.InputValueAsync();
        var lastName = await _clientDetailsPage.LastName.InputValueAsync();
        var clientDisplayName = $"Mrs {firstName} {lastName} CBE";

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

        // --- Step 2: Log out and re-login as DAApprover ---
        await _loginPage!.LoginToMultrees(
            Env.GetString("DAApprover"),
            Env.GetString("DAA_PASSWORD")
        );

        // --- Step 3: Find the client profile and add a second investment account ---
        await _onboardingPage!.SearchForExistingClientAsync(clientDisplayName);
        await _accountDetailsPage!.GotoAccountDetailsTab();
        await _accountDetailsPage!.CreateInvestmentAccountAsync
        (
            "Trading",
            "Second Investment Account Post Onboarding",
            "Discretionary",
            "Yes",
            "Capital Only",
            "EUR",
            "Local Currency",
            "Local Currency"
        );
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Second Investment Account Post Onboarding" })).ToBeVisibleAsync();
    }
}
