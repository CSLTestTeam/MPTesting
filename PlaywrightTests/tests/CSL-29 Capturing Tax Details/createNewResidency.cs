using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]

public class CSL29_CreateNewTaxResidency : BaseTest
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
    public async Task AddNewResidency()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.ClickTaxResidencyDetailsTab();
        await _taxResidencyDetailsPage!.AddNewTaxResidency();
        await _taxResidencyDetailsPage!.AddNewTaxResidencyDetails
        (
            "United Kingdom",
            "2020-01-01",
            "Ireland",
            24,
            "April"
        );
        await Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "United Kingdom" }).ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "United Kingdom" })).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "Ireland" })).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "01 Jan 2020" })).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "24" })).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "April" })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task AddMultipleResidencies()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.ClickTaxResidencyDetailsTab();
        //Add first residency
        await _taxResidencyDetailsPage!.AddNewTaxResidency();
        await _taxResidencyDetailsPage!.AddNewTaxResidencyDetails
        (
            "United Kingdom",
            "2020-01-01",
            "Ireland",
            24,
            "April"
        );
        await Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "United Kingdom" }).ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "United Kingdom" })).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "Ireland" })).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "01 Jan 2020" })).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "24" })).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "April" })).ToBeVisibleAsync();
        //Add second residency
        await _accountDetailsPage!.GotoAccountDetailsTab();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _clientDetailsPage!.ClickTaxResidencyDetailsTab();
        await Page.WaitForTimeoutAsync(5000);
        await _taxResidencyDetailsPage!.AddNewTaxResidency();
        await _taxResidencyDetailsPage!.AddNewTaxResidencyDetails
        (
            "Albania",
            "2021-02-01",
            "Kazakhstan",
            12,
            "May"
        );
        //Verify both residencies are displayed
        await Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Albania" }).ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "Kazakhstan" })).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "Albania" })).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "01 Feb 2021" })).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "May" })).ToBeVisibleAsync();
    }

    [TestMethod]

    public async Task RemoveResidency()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.ClickTaxResidencyDetailsTab();
        //Add residency
        await _taxResidencyDetailsPage!.AddNewTaxResidency();
        await _taxResidencyDetailsPage!.AddNewTaxResidencyDetails
        (
            "United Kingdom",
            "2020-01-01",
            "Ireland",
            24,
            "April"
        );
        await Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "United Kingdom" }).ClickAsync();
        await _taxResidencyDetailsPage.DeleteResidency();
        await _taxResidencyDetailsPage.ConfirmDeleteTaxResidency();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "United Kingdom" })).Not.ToBeVisibleAsync();
    }

    [TestMethod]

    public async Task CancelResidencyDelete()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.ClickTaxResidencyDetailsTab();
        //Add residency
        await _taxResidencyDetailsPage!.AddNewTaxResidency();
        await _taxResidencyDetailsPage!.AddNewTaxResidencyDetails
        (
            "United States of America",
            "2020-01-01",
            "Ireland",
            24,
            "April"
        );
        await Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "United States of America" }).ClickAsync();
        await _taxResidencyDetailsPage.DeleteResidency();
        await _taxResidencyDetailsPage.CancelDeleteTaxResidency();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("dd", new() { HasText = "United States of America" })).ToBeVisibleAsync();
    }

    [TestMethod]

    public async Task AddResidencyWithFutureDate()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.ClickTaxResidencyDetailsTab();
        await _taxResidencyDetailsPage!.AddNewTaxResidency();
        await _taxResidencyDetailsPage!.AddNewTaxResidencyDetails
        (
            "United Kingdom",
            "2036-03-01",
            "Ireland",
            24,
            "April"
        );
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("The residency effective date")).ToBeVisibleAsync();
    }
}         