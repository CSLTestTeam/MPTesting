using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]
public class CSL235_EntityDetailsGreenJourney : BaseTest
{
    private EntityDetailsPage? _entityDetailsPage;
    private OnboardingPage? _onboardingPage;
    private ClientDetailsPage? _clientDetailsPage;
    private TaxResidencyDetailsPage? _taxResidencyDetailsPage;


    [TestInitialize]
    public async Task SetUp()
    {
        _entityDetailsPage = new EntityDetailsPage(Page);
        _onboardingPage = new OnboardingPage(Page);
        _clientDetailsPage = new ClientDetailsPage(Page);
        _taxResidencyDetailsPage = new TaxResidencyDetailsPage(Page);
    }

     [TestMethod]

    public async Task EntityDetailsGreenJourney()
    {
        await _clientDetailsPage!.GoToWebsite();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage.EntityButton.ClickAsync();
        await _entityDetailsPage!.SelectClientType("Restricted");
        await Expect(_entityDetailsPage.ClientTypeSelector).ToContainTextAsync("Restricted");
        await _entityDetailsPage.SelectLegalStructure("Company");
        await Expect(_entityDetailsPage.LegalStructureSelector).ToContainTextAsync("Company");
        await _entityDetailsPage.InputEntityName("Test Entity Name");
        await Expect(_entityDetailsPage.EntityNameInput).ToHaveValueAsync("Test Entity Name");
        await _entityDetailsPage.InputRegNumber("12345678");
        await Expect(_entityDetailsPage.RegistrationNumberInput).ToHaveValueAsync("12345678");
        await _entityDetailsPage.InputIncorporationDate("2000-01-01");
        await Expect(_entityDetailsPage.SelectIncorporationDate).ToHaveValueAsync("2000-01-01");
        await _entityDetailsPage.SelectCountryOfIncorporation("Ireland (IE)");
        await Expect(_entityDetailsPage.CountryOfIncorporationSelector).ToContainTextAsync("Ireland (IE)");
        await _entityDetailsPage.SelectBaseCurrency("British Pound");
        await Expect(_entityDetailsPage.BaseCurrencySelector).ToContainTextAsync("British Pound");
        await _entityDetailsPage.SelectAccountingMethodology("FIFO");
        await Expect(_entityDetailsPage.AccountingMethodologySelector).ToContainTextAsync("FIFO");
    }

    [TestMethod]

    public async Task CanOnlyAddSingleTaxResidency()
    {
        await _clientDetailsPage!.GoToWebsite();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage.EntityButton.ClickAsync();
        await _entityDetailsPage!.ClickTaxResidencyDetailsTab();
        await _taxResidencyDetailsPage!.AddNewTaxResidency();
        await _entityDetailsPage!.AddNewEntityTaxResidencyDetails
        (
            "United Kingdom",
            "2020-01-01",
            "Ireland",
            24,
            "April"
        );
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Tax Residency" }).Nth(0)).ToBeDisabledAsync();
    }
}