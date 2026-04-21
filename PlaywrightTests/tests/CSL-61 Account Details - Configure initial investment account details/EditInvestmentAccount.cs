using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]

public class CSL61_EditCreatedInvesmentAccount : BaseTest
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

    public async Task EditInvestmentAccount()

    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _accountDetailsPage!.CreateInvestmentAccountAsync
        (
            "Trading",
            "Test Edit Investment account",
            "Discretionary",
            "Yes",
            "Capital Only",
            "British Pound",
            "Local Currency",
            "Local Currency"
        );
        await Page.WaitForTimeoutAsync(5000);
        await Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Test Edit Investment account" }).ClickAsync();
        await _accountDetailsPage!.EditInvestmentAccountAsync
        (
            "Test Edit Investment account - Edited",
            "Bespoke Risk 1"
        );
        await Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Test Edit Investment account - Edited" }).ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "Bespoke Risk 1" })).ToBeVisibleAsync();
    }
}