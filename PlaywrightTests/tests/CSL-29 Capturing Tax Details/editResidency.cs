using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]

public class CSL29_EditTaxResidency : BaseTest
{
    private ClientDetailsPage? _clientDetailsPage;
    private OnboardingPage? _onboardingPage;
    private AccountDetailsPage? _accountDetailsPage;
    private TaxResidencyDetailsPage? _taxResidencyDetailsPage;

    [TestInitialize]
    public async Task SetUp()
    {
        _clientDetailsPage = new ClientDetailsPage(Page);
        _onboardingPage = new OnboardingPage(Page);
        _accountDetailsPage = new AccountDetailsPage(Page);
        _taxResidencyDetailsPage = new TaxResidencyDetailsPage(Page);
    }

    [TestMethod] 

    public async Task EditAddedResidency()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.ClickTaxResidencyDetailsTab();
        await _taxResidencyDetailsPage!.AddNewTaxResidency();
        await _taxResidencyDetailsPage!.AddNewTaxResidencyDetails
        (
            "United Kingdom",
            "2020-01-01",
            "United Kingdom",
            1,
            "January"
        );
        await _accountDetailsPage!.GotoAccountDetailsTab();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _clientDetailsPage!.ClickTaxResidencyDetailsTab();
        await Page.WaitForTimeoutAsync(5000);
        await _taxResidencyDetailsPage.EditTaxResidencyButton.ClickAsync();
        await _taxResidencyDetailsPage.EditTaxResidencyDetails
        (
            "United States of America",
            "2019-04-01",
            "Ireland",
            24,
            "April"
        );
        await Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "United States of America" }).ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "Ireland" })).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "United States of America" })).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "01 Apr 2019" })).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "April" })).ToBeVisibleAsync();
    }
}