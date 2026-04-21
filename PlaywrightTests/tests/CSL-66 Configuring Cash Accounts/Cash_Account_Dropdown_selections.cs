using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]

public class CSL66_CashAccountDropdownSelectors : BaseTest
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

    public async Task SelectCashAccountType()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _accountDetailsPage!.GotoAccountDetailsTab();
        await _accountDetailsPage.ClickAddInvestmentAccountButtonAsync();
        await _accountDetailsPage.SelectCashAccountTypeAsync("Capital/Income");
        await Expect(_accountDetailsPage.CashAccountType).ToHaveTextAsync("Capital/Income");
    }

    [TestMethod]

    public async Task SelectCapitalCorporateActions()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _accountDetailsPage!.GotoAccountDetailsTab();
        await _accountDetailsPage.ClickAddInvestmentAccountButtonAsync();
        await _accountDetailsPage.SelectCorporateActionsRepatriationAsync("Local Currency");
        await Expect(_accountDetailsPage.CorporateActionsRepatriation).ToHaveTextAsync("Local Currency");
    }

    [TestMethod]

    public async Task SelectIncomerRepatriation()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _accountDetailsPage!.GotoAccountDetailsTab();
        await _accountDetailsPage.ClickAddInvestmentAccountButtonAsync();
        await _accountDetailsPage.SelectIncomeRepatriationAsync("Local Currency");
        await Expect(_accountDetailsPage.IncomeRepatriation).ToHaveTextAsync("Local Currency");
    }
}