using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;
using static PlaywrightTests.Helpers.ValidationMessageHelpers;
namespace PlaywrightTests;

[TestClass]

public class CSL61_AccountDetailsConfigureInitialInvestmentCommissionApplicable : BaseTest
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

    public async Task CommissionApplicableYes()

    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _accountDetailsPage!.GotoAccountDetailsTab();
        await _accountDetailsPage.ClickAddInvestmentAccountButtonAsync();
        await Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Add investment account" }).ClickAsync();
        await _accountDetailsPage.IsCommissionApplicableCheckBox.ClickAsync();
        await Expect(_accountDetailsPage.CommissionBandSelector).ToBeVisibleAsync();
    }

    [TestMethod]

    public async Task AddCommissionBand()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _accountDetailsPage!.GotoAccountDetailsTab();
        await _accountDetailsPage.ClickAddInvestmentAccountButtonAsync();
        await Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Add investment account" }).ClickAsync();
        await _accountDetailsPage.CheckCommissionBox();
        await _accountDetailsPage.SelectCommissionBand("Commission Band 1");
        await Page.WaitForTimeoutAsync(500);
        var selectedBand = await _accountDetailsPage.CommissionBandSelector.InnerTextAsync();
        Assert.AreEqual("Commission Band 1", selectedBand);
    }
} 