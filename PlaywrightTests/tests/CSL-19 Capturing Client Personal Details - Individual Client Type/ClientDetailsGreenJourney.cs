using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]
public class CSL19_ClientDetailsGreenJourney : BaseTest
{

    private ClientDetailsPage? _clientDetailsPage;
    private OnboardingPage? _onboardingPage;


    [TestInitialize]
    public async Task SetUp()
    {
        _clientDetailsPage = new ClientDetailsPage(Page);
        _onboardingPage = new OnboardingPage(Page);
    }

   
    [TestMethod]
    public async Task ClientDetailsValidInputs()
    {
        //Fill in Client Details Page
        await _clientDetailsPage!.GoToWebsite();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage.IndividualButton.ClickAsync();
        await _clientDetailsPage.SelectIndividualOption("Private Client");
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Private Client " })).ToBeVisibleAsync();
        await _clientDetailsPage.SelectTitle("Mr");
        await Expect(_clientDetailsPage.Title).ToContainTextAsync("Mr");
        await _clientDetailsPage.EnterFirstNameAsync("Michael");
        await Expect(_clientDetailsPage.FirstName).ToHaveValueAsync("Michael");
        await _clientDetailsPage.EnterLastNameAsync("Jordan");
        await Expect(_clientDetailsPage.LastName).ToHaveValueAsync("Jordan");
        await _clientDetailsPage.SelectSuffix("CBE");
        await Expect(_clientDetailsPage.Suffix).ToContainTextAsync("CBE");
        await _clientDetailsPage.EnterDateOfBirth("1976-07-31");
        await Expect(_clientDetailsPage.DateOfBirth).ToHaveValueAsync("1976-07-31");
        await _clientDetailsPage.SelectCountryOfBirth("Spain");
        await Expect(_clientDetailsPage.CountryOfBirth).ToContainTextAsync("Spain");
        await _clientDetailsPage.SelectCountryOfNationality("United Kingdom");
        await Expect(_clientDetailsPage.CountryOfNationality).ToContainTextAsync("United Kingdom");
    }
}