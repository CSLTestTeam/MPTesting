using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]

public class CSL66_CashAccountCurrencies : BaseTest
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

    public async Task BaseCurrencyDisplays()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _accountDetailsPage!.GotoAccountDetailsTab();
        await _accountDetailsPage.ClickAddInvestmentAccountButtonAsync();
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "GBP " })).ToBeVisibleAsync(); 
    }

    [TestMethod]

    public async Task AddAdditionalCurrency()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _accountDetailsPage!.GotoAccountDetailsTab();
        await _accountDetailsPage.ClickAddInvestmentAccountButtonAsync();
        await _accountDetailsPage.Currencies.ClickAsync();
        await Page.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = "US Dollar" }).ClickAsync();
        await Page.Keyboard.PressAsync("Tab");
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "GBP USD  " })).ToBeVisibleAsync();
    }
}