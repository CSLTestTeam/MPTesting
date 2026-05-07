using System.Runtime.CompilerServices;
using Microsoft.Playwright;
using PlaywrightTests.Helpers;

namespace PlaywrightTests.Pages;

public class EntityDetailsPage
{
    private readonly Microsoft.Playwright.IPage _page;


    public EntityDetailsPage(Microsoft.Playwright.IPage page)
    {
        _page = page;
    }

    //Selectors
    public ILocator ClientTypeSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"formModel.TypeCode\"]");
    public ILocator LegalStructureSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"formModel.LegalStructureCode\"]");
    public ILocator EntityNameInput => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name=\"formModel.Name\"]");
    public  ILocator EntityTypeSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name=\"formModel.LegalEntityIdentifier\"]");
    public ILocator RegistrationNumberInput => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name=\"formModel.RegistrationNumber\"]");
    public ILocator SelectIncorporationDate => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByPlaceholder("Select date");
    public ILocator CountryOfIncorporationSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"formModel.IncorporationCountryCode\"]");
    public ILocator BaseCurrencySelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"formModel.BaseCurrencyCode\"]");
    public ILocator AccountingMethodologySelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"formModel.AccountingMethodologyCode\"]");
    public ILocator GIINInput => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name=\"formModel.GlobalIntermediaryIdentificationNumber\"]");
    public ILocator TaxResidencyTab => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Tax details" });
    public ILocator CountryOfResidency => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_taxResidencyFormModel.CountryCode\"]");
    public ILocator ResidencyEffectiveDate => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByPlaceholder("Select date");
    public ILocator Domicile => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_taxResidencyFormModel.DomicileCountryCode\"]");
    public ILocator TaxYearEndDay => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_taxResidencyFormModel.TaxYearEndDay\"]");
    public ILocator TaxYearEndMonth => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_taxResidencyFormModel.TaxYearEndMonth\"]");
    public ILocator TaxpayerIdentificationNumber => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Textbox, new() { Name = "Taxpayer Identification Number" });

    //Methods

    public async Task SelectClientType(string clientType)
    {
        await ClientTypeSelector.ClickAsync();
        var clientTypeSelector = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenClientType = clientTypeSelector.GetByRole(AriaRole.Option, new() { Name = clientType, Exact = true });
        await ChosenClientType.ClickAsync();
    }

    public async Task SelectLegalStructure(string legalStructure)
    {
        await LegalStructureSelector.ClickAsync();
        var legalStructureSelector = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenLegalStructure = legalStructureSelector.GetByRole(AriaRole.Option, new() { Name = legalStructure, Exact = true });
        await ChosenLegalStructure.ClickAsync();
    }

    public async Task InputEntityName(string entityName)
    {
        await EntityNameInput.FillAsync(entityName);
    }

    public async Task InputRegNumber(string regNumber)
    {
        await RegistrationNumberInput.FillAsync(regNumber);
    }

    public async Task InputIncorporationDate(string date) //USE YYYY-MM-DD FORMAT
    {
        await SelectIncorporationDate.FillAsync(date);
    }

    public async Task SelectCountryOfIncorporation(string country)
    {
        await CountryOfIncorporationSelector.ClickAsync();
        var countrySelector = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenCountry = countrySelector.GetByRole(AriaRole.Option, new() { Name = country, Exact = true });
        await ChosenCountry.ClickAsync();
    }   

    public async Task SelectBaseCurrency(string currency)
    {
        await BaseCurrencySelector.ClickAsync();
        var currencySelector = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenCurrency = currencySelector.GetByRole(AriaRole.Option, new() { Name = currency, Exact = true });
        await ChosenCurrency.ClickAsync();
    }

    public async Task SelectAccountingMethodology(string methodology)
    {
        await AccountingMethodologySelector.ClickAsync();
        var roleSelector = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenMethod = roleSelector.GetByRole(AriaRole.Option, new() { Name = methodology, Exact = true });
        await ChosenMethod.ClickAsync();
    }

    public async Task InputGIINNumber(string giin)
    {
        await GIINInput.FillAsync(giin);
    }

    public async Task ClickTaxResidencyDetailsTab()
    {
        await TaxResidencyTab.ClickAsync();
    }

    public async Task UnfocusElement()
    {
        await _page.Keyboard.PressAsync("Tab");
    }

    public async Task EnterTaxpayerIdentificationNumber(string tin)
    {
        await TaxpayerIdentificationNumber.FillAsync(tin);
    }

    public async Task SelectCountryOfResidency(string country)
    {
        await CountryOfResidency.ClickAsync();
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = country }).ClickAsync();
    }
    public async Task SelectResidencyDate(string date)
    {
        await ResidencyEffectiveDate.FillAsync(date);
    }
    public async Task SelectDomicile(string country)
    {
        await Domicile.ClickAsync();
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = country }).ClickAsync();
    }
    public async Task SelectTaxYearEndDay(int taxYearEndDay)
    {
        await TaxYearEndDay.ClickAsync();
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = taxYearEndDay.ToString() }).Nth(0).ClickAsync();
    }
    public async Task SelectTaxYearEndMonth(string month)
    {
        await TaxYearEndMonth.ClickAsync();
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = month }).Nth(0).ClickAsync();

    }

    public async Task AddNewEntityTaxResidencyDetails
    (
        string country, 
        string date, 
        string domicileCountry, 
        int taxYearEndDay, 
        string taxYearEndMonth
    )
    {
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = " Tax residency" }).ClickAsync();
        await SelectCountryOfResidency(country);
        await SelectResidencyDate(date);
        await SelectDomicile(domicileCountry);
        await SelectTaxYearEndDay(taxYearEndDay);
        await SelectTaxYearEndMonth(taxYearEndMonth);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Add tax residency" }).ClickAsync();
    }

    public async Task EntityDetailsGreenJourneyPT()
    {
        var entityName = "Test Entity Name " + DateTime.Now.Ticks;
        await SelectClientType("Charity"); 
        await SelectLegalStructure("Company");        
        await InputEntityName(entityName);        
        await InputRegNumber("12345678");       
        await InputIncorporationDate("2000-01-01");        
        await SelectCountryOfIncorporation("Ireland");        
        await SelectBaseCurrency("GBP");
        await SelectAccountingMethodology("FIFO");
    }
}