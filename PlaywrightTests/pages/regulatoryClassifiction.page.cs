using Microsoft.Playwright;

namespace PlaywrightTests.Pages;

public class RegulatoryClassificationPage
{
    private readonly Microsoft.Playwright.IPage _page;


    public RegulatoryClassificationPage(Microsoft.Playwright.IPage page)
    {
        _page = page;
    }

    //Selectors
    public ILocator RegulatoryClassificationTab => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Regulatory classification" });
    public ILocator EntityClassificationSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"crsModel.ClassificationTypeId\"]");
    public ILocator CRSReportingSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"crsModel.IsCrsReportingJurisdiction\"]");
    public ILocator CRSControllingPersonResidesSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"crsModel.HasControllingPersonInCrsCountry\"]");
    public ILocator CRSControllingPersonButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Add CRS controlling person" });
    public ILocator FFIOrNFESelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"fatcaModel.IsFiOrNfe\"]");
    public ILocator FATCAExemptSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"fatcaModel.IsExemptFromFatca\"]");
    public ILocator ExemptionReasonSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"fatcaModel.ExemptionReason\"]");
    public ILocator PassiveOrForeignNFFESelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"fatcaModel.IsPassive\"]");
    public ILocator USControllingPersonSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"fatcaModel.HasUsControllingPersons\"]");
    public ILocator AddFATCAPersonButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Add FATCA controlling person", Exact = true });
    public ILocator CPRoleSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_formModel.RoleCode\"]");
    public ILocator CPFirstNameInput => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name=\"_formModel.FirstName\"]");
    public ILocator CPLastNameInput => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name=\"_formModel.LastName\"]");
    public ILocator CountryOfResidenceSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_formModel.CountryOfTaxResidencyCode\"]");
    public ILocator TaxPayerIdentificationNumberInput => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name=\"_formModel.TaxpayerIdentificationNumber\"]");
    public ILocator AddressTypeSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_formModel.AddressTypeCode\"]");
    public ILocator AddressLine1Input => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name=\"_formModel.AddressLine1\"]");
    public ILocator AddressLine2Input => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name=\"_formModel.AddressLine2\"]");
    public ILocator AddressLine3Input => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name=\"_formModel.AddressLine3\"]");
    public ILocator CityInput => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name=\"_formModel.CityTown\"]");
    public ILocator CountyInput => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name=\"_formModel.County\"]");
    public ILocator PostcodeInput => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name=\"_formModel.Postcode\"]");
    public ILocator CountrySelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_formModel.Country\"]");
    public ILocator AddControllingPersonButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Add controlling person", Exact = true });
    public ILocator DiscardButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Discard", Exact = true }); 

    private async Task SelectOption(ILocator selector, string optionName)
    {
        await selector.ClickAsync();
        var listbox = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        var option = listbox.GetByRole(AriaRole.Option, new() { Name = optionName, Exact = true });
        await option.ClickAsync();
    }

    public async Task SelectEntityClassification(string classification)
    {
        await SelectOption(EntityClassificationSelector, classification);
    }

    public async Task SelectCRSReporting(string selectedOption)
    {
        await SelectOption(CRSReportingSelector, selectedOption);
    }

    public async Task SelectCRSControllingPersonResides(string selectedOption)
    {
        await SelectOption(CRSControllingPersonResidesSelector, selectedOption);
    }

    public async Task SelectFFIOrNFE(string selectedOption)
    {
        await SelectOption(FFIOrNFESelector, selectedOption);
    }

    public async Task SelectFATCAExempt(string selectedOption)
    {
        await SelectOption(FATCAExemptSelector, selectedOption);
    }

    public async Task SelectExemptionReason(string selectedReason)
    {
        await SelectOption(ExemptionReasonSelector, selectedReason);
    }

    public async Task SelectPassiveOrForeignNFFE(string selectedOption)
    {
        await SelectOption(PassiveOrForeignNFFESelector, selectedOption);
    }

    public async Task SelectUSControllingPerson(string selectedOption)
    {
        await SelectOption(USControllingPersonSelector, selectedOption);
    }

    public async Task SelectCPRole(string selectedRole)
    {
        await SelectOption(CPRoleSelector, selectedRole);
    }

    public async Task FillCPFirstName(string firstName)
    {
        await CPFirstNameInput.FillAsync(firstName);
    }

    public async Task FillCPLastName(string lastName)
    {
        await CPLastNameInput.FillAsync(lastName);
    }

    public async Task SelectCPCountryOfResidence(string country)
    {
        await SelectOption(CountryOfResidenceSelector, country);
    }

    public async Task FillCPTaxPayerIdentificationNumber(string tin)
    {
        await TaxPayerIdentificationNumberInput.FillAsync(tin);
    }

    public async Task SelectCPAddressType(string addressType)
    {
        await SelectOption(AddressTypeSelector, addressType);
    }

    public async Task FillCPAddressLine1(string addressLine1)
    {
        await AddressLine1Input.FillAsync(addressLine1);
    }

    public async Task FillCPAddressLine2(string addressLine2)
    {
        await AddressLine2Input.FillAsync(addressLine2);
    }

    public async Task FillCPAddressLine3(string addressLine3)
    {
        await AddressLine3Input.FillAsync(addressLine3);
    }

    public async Task FillCPCity(string city)
    {
        await CityInput.FillAsync(city);
    }

    public async Task FillCPCounty(string county)
    {
        await CountyInput.FillAsync(county);
    }

    public async Task FillCPPostcode(string postcode)
    {
        await PostcodeInput.FillAsync(postcode);
    }

    public async Task SelectCPCountry(string country)
    {
        await SelectOption(CountrySelector, country);
    }

    public async Task ClickAddControllingPerson()
    {
        await AddControllingPersonButton.ClickAsync();
    }

    public async Task ClickDiscard()
    {
        await DiscardButton.ClickAsync();
    }

    public async Task AddRegulatoryClassificationNoFATCA
    (
        string classification, 
        string crsReporting, 
        string crsControllingPersonResides,
        string ffiOrNfe,
        string fatcaExempt
    )
    {
        await SelectEntityClassification(classification);
        await SelectCRSReporting(crsReporting);
        await SelectCRSControllingPersonResides(crsControllingPersonResides);
        await SelectFFIOrNFE(ffiOrNfe);
        await SelectFATCAExempt(fatcaExempt);
    }
}