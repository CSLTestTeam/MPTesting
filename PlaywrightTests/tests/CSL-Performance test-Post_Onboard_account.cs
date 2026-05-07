using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]
public class PostOnboardingAccountAddition : BaseTest
{
    private ClientDetailsPage? _clientDetailsPage;
    private OnboardingPage? _onboardingPage;
    private AccountDetailsPage? _accountDetailsPage;
    private OnboardedClientPage? _onboardedClientPage;


    [TestInitialize]
    public async Task SetUp()
    {
        _clientDetailsPage = new ClientDetailsPage(Page);
        _onboardingPage = new OnboardingPage(Page);
        _accountDetailsPage = new AccountDetailsPage(Page);
        _onboardedClientPage = new OnboardedClientPage(Page);
    }

    [TestMethod]

    public async Task AddAccountToOnboardedClient()
    {
        // Onboard a new client
        await _clientDetailsPage!.GoToWebsite();
        await _onboardedClientPage!.ClickOnboardedClientTabAsync();
        await _onboardedClientPage.SearchForClientAsync("Account Adding Guy");
        await Page.WaitForTimeoutAsync(1000);
        await _onboardedClientPage.ClickAddAccountButtonAsync();
        await Page.WaitForTimeoutAsync(1000);
        await _onboardedClientPage.ClickNewAccountButtonAsync();

        // Fill in account details and submit
        string investmentAccountName = $"Investment Account {Guid.NewGuid()}";
        await _accountDetailsPage!.AddPostInvestmentAccountAsync
        (
            "Trading",
            investmentAccountName,
            "Discretionary",
            "Onshore",
            "Yes",
            "Capital Only",
            "USD",
            "Local Currency",
            "Local Currency"
        );


        // Verify account is added to the client
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(investmentAccountName).Nth(0)).ToBeVisibleAsync();
    }

}