using Microsoft.Playwright;

namespace PlaywrightTests.Pages;

public class TaxResidencyDetailsPage
{
    private readonly IPage _page;

    public TaxResidencyDetailsPage(IPage page)
    {
        _page = page;
    }

    //Selectors
    public ILocator CountryOfResidency => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_taxResidencyFormModel.CountryCode\"]");
    public ILocator ResidencyEffectiveDate => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByPlaceholder("Select date");
    public ILocator Domicile => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_taxResidencyFormModel.DomicileCountryCode\"]");
    public ILocator TaxYearEndDay => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_taxResidencyFormModel.TaxYearEndDay\"]");
    public ILocator TaxYearEndMonth => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_taxResidencyFormModel.TaxYearEndMonth\"]");
    public ILocator NationalInsuranceNumber => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Textbox, new() { Name = "National Insurance Number" });
    public ILocator TaxpayerIdentificationNumber => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Textbox, new() { Name = "Taxpayer Identification Number" });
    public ILocator DeleteTaxResidencyButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("i[class='leading-0 bi bi-trash text-multrees-primary-70']");
    public ILocator EditTaxResidencyButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("i[class='leading-0 bi bi-pencil text-multrees-primary-70']");
    public ILocator ModalCancelButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Cancel" });
    public ILocator ModalConfirmButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Delete" });    
    public ILocator Next => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Next" });

    public async Task AddNewTaxResidency()
    {
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Tax residency" }).ClickAsync();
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
    public async Task EnterNationalInsuranceNumber(string niNumber)
    {
        await NationalInsuranceNumber.FillAsync(niNumber);
    }
    public async Task EnterTaxpayerIdentificationNumber(string tin)
    {
        await TaxpayerIdentificationNumber.FillAsync(tin);
    }
    public async Task TaxClickNext()
    {
        await Next.ClickAsync();
    }
    public async Task DeleteResidency()
    {
        await DeleteTaxResidencyButton.ClickAsync();
    }
    public async Task AddNewTaxResidencyDetails
    (
        string country, 
        string date, 
        string domicileCountry, 
        int taxYearEndDay, 
        string taxYearEndMonth
    )
    {
        await SelectCountryOfResidency(country);
        await SelectResidencyDate(date);
        await SelectDomicile(domicileCountry);
        await SelectTaxYearEndDay(taxYearEndDay);
        await SelectTaxYearEndMonth(taxYearEndMonth);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Add tax residency" }).ClickAsync();
    }

    public async Task EditTaxResidencyDetails
    (
        string country, 
        string date, 
        string domicileCountry, 
        int taxYearEndDay, 
        string taxYearEndMonth 
    )
    {
        await SelectCountryOfResidency(country);
        await SelectResidencyDate(date);
        await SelectDomicile(domicileCountry);
        await SelectTaxYearEndDay(taxYearEndDay);
        await SelectTaxYearEndMonth(taxYearEndMonth);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Update tax residency" }).ClickAsync();
    }

    public async Task ConfirmDeleteTaxResidency()
    {
        await ModalConfirmButton.ClickAsync();
    }

    public async Task CancelDeleteTaxResidency()
    {
        await ModalCancelButton.ClickAsync();
    }

    public async Task TaxResidencyGreenJourneyCreate()
    {
        await AddNewTaxResidencyDetails
        (
            "United Kingdom",
            "2024-03-01",
            "Ireland",
            24,
            "April"
        );
    }
}