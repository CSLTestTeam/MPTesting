using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]

public class CSL61_DeleteCreatedInvesmentAccount : BaseTest
{
    private ClientDetailsPage? _clientDetailsPage;
    private OnboardingPage? _onboardingPage;
    private AccountDetailsPage? _accountDetailsPage;

    [TestInitialize]
    public async Task SetUp()
    {
        _clientDetailsPage = new ClientDetailsPage(Page);
        _onboardingPage = new OnboardingPage(Page);
        _accountDetailsPage = new AccountDetailsPage(Page);
    }

    [TestMethod]

    public async Task DeleteInvestmentAccount()

    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _accountDetailsPage!.CreateInvestmentAccountAsync
        (
            "Trading",
            "Test Delete Investment account",
            "Discretionary",
            "Yes",
            "Capital Only",
            "British Pound",
            "Local Currency",
            "Local Currency"
        );
        await _accountDetailsPage.DeleteInvestmentAccountAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "Test Delete Investment account" })).Not.ToBeVisibleAsync();
    }
}