using Microsoft.Playwright;
using PlaywrightTests.Helpers;
using DotNetEnv;

namespace PlaywrightTests.Pages;

public class ClientDetailsPage
{
    private readonly Microsoft.Playwright.IPage _page;
    private readonly string OnboardingURL = Env.GetString("OnboardingURL");


    public ClientDetailsPage(Microsoft.Playwright.IPage page)
    {
        _page = page;
    }


    //Selectors
    public ILocator IndividualType => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Select individual type" });
    public ILocator Title => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Title" });
    public ILocator FirstName => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='formModel.FirstName']");
    public ILocator LastName => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='formModel.LastName']");
    public ILocator ContactDetailsTab => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button:has-text('Contact Details')");
    public ILocator TaxDetailsTab => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button:has-text('Tax Details')");
    public ILocator AccountDetailsTab => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button:has-text('Account Details')");
    public ILocator ReviewAndSubmitTab => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button:has-text('Review & submit')");
    public ILocator Suffix => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name='formModel.SuffixCode']");
    public ILocator CountryOfBirth => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name='formModel.CountryOfBirthCode']");
    public ILocator DateOfBirth => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='formModel.DateOfBirth']");
    public ILocator CountryOfNationality => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name='formModel.CountryOfNationalityCode']");
    public ILocator HighRiskClient => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name='formModel.IsHighRisk']");
    public ILocator PolitcallyExposed => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name='formModel.IsPoliticallyExposedPerson']");
    public ILocator SignOffDate => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='formModel.EnhancedDdSignOffDate']");
    public ILocator DueDiligenceCheckbox => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='formModel.IsEnhancedDdSignedOff']");
    public ILocator BaseCurrency => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name='formModel.BaseCurrencyCode']");
    public ILocator AccountingMethodology => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name='formModel.AccountingMethodologyCode']");
    public ILocator AddClientIdentifierButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("span.btn-label:has-text('Add Client Identifier')");
    public ILocator ClientIdentifierType => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_formModel.TypeCode\"]");
    public ILocator ClientIdentifierValue => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='_formModel.Value']");
    public ILocator CreateClientIdentifierButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Add client identifier", Exact = true }).Nth(1);
    public ILocator UpdateClientIdentifierButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Update client identifier", Exact = true });
    public ILocator ToastContinueButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Continue" });
    public ILocator ToastCloseButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Close" });
    public ILocator SaveAsDraftButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("span.btn-label:has-text('Save as Draft')");
    public ILocator Next => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("span.btn-label:has-text('Next')");
    public ILocator Previous => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("span.btn-label:has-text('Previous')");
    public ILocator AssignRelationshipManagerButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Add relationship manager" }).Nth(0);
    public ILocator ModalAddButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByTestId("modal-content").GetByRole(AriaRole.Button, new() { Name = "Add relationship manager" });
    public ILocator ModalDiscardRelationshipManager => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Discard" });
    public ILocator RelationshipManagerNameSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_formModel.NameCode\"]");
    public ILocator RelationshipManagerRoleSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_formModel.RoleCode\"]");
    public ILocator DeleteRelationshipManager => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("i[class='leading-0 bi bi-trash text-multrees-primary-70']");
    public ILocator CofirmDeleteRelationshipManager => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Delete" });
    public ILocator CancelDeleteRelationshipManager => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Cancel" });
    public ILocator EditManagerButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("i[class='leading-0 bi bi-pencil text-multrees-primary-70']");


    //Methods

    public async Task GoToWebsite()
    {
        var baseUrl = TestConfig.Instance.BaseUrl;
        await _page.GotoAsync(OnboardingURL);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task EnterFirstNameAsync(string firstName)
    {
        await FirstName.ScrollIntoViewIfNeededAsync();
        await FirstName.FillAsync(firstName);
        var FirstNameValue = await FirstName.InputValueAsync();
        StringAssert.Contains(FirstNameValue, firstName);
    }

    public async Task EnterLastNameAsync(string lastName)
    {
        await LastName.FillAsync(lastName);
        var LastNameValue = await LastName.InputValueAsync();
        StringAssert.Contains(LastNameValue, lastName);
    }

    public async Task SelectIndividualOption(string option)
    {
        await IndividualType.ClickAsync();
        var individualTypeBox = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenOption = individualTypeBox.GetByRole(AriaRole.Option, new() { Name = option, Exact = true });
        await ChosenOption.ClickAsync();
    }

    public async Task SelectTitle(string TitleType)
    {
        await Title.ScrollIntoViewIfNeededAsync();
        await Title.ClickAsync();
        var titlebox = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenTitle = titlebox.GetByRole(AriaRole.Option, new() { Name = TitleType, Exact = true });
        await ChosenTitle.ClickAsync();
    }

    public async Task SelectSuffix(string SuffixType)
    {
        await Suffix.ClickAsync();
        var suffixbox = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenTitle = suffixbox.GetByRole(AriaRole.Option, new() { Name = SuffixType, Exact = true });
        await ChosenTitle.ClickAsync();
    }

    public async Task EnterDateOfBirth(string DOB)
    {
        await DateOfBirth.FillAsync(DOB);
        var DOBValue = await DateOfBirth.InputValueAsync();
        StringAssert.Contains(DOBValue, DOB);
    }

    public async Task SelectCountryOfBirth(string Country)
    {
        await CountryOfBirth.ClickAsync();
        var birthbox = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenCountry = birthbox.GetByRole(AriaRole.Option, new() { Name = Country, Exact = true });
        await ChosenCountry.ClickAsync();
    }

    public async Task SelectCountryOfNationality(string Nationality)
    {
        await CountryOfNationality.ClickAsync();
        var nationalitybox = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenNationality = nationalitybox.GetByRole(AriaRole.Option, new() { Name = Nationality, Exact = true });
        await ChosenNationality.ClickAsync();
    }

    public async Task SelectHighRiskClient(string Risk)
    {
        await HighRiskClient.ClickAsync();
        var riskbox = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenRisk = riskbox.GetByRole(AriaRole.Option, new() { Name = Risk, Exact = true });
        await ChosenRisk.ClickAsync();
    }

    public async Task SelectPoliticallyExposed(string Exposure)
    {
        await PolitcallyExposed.ClickAsync();
        await _page.WaitForTimeoutAsync(500); // Wait for the options to load
        var politicallbox = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenExposure = politicallbox.GetByRole(AriaRole.Option, new() { Name = Exposure, Exact = true });
        await ChosenExposure.ClickAsync();
    }

    public async Task EnterSignOffDate(string Date)
    {
        await SignOffDate.FillAsync(Date);
        var DateValue = await SignOffDate.InputValueAsync();
        StringAssert.Contains(DateValue, Date);
    }

    public async Task SelectBaseCurrency(string Currency)
    {
        await BaseCurrency.ClickAsync();
        var currency = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenCurrency = currency.GetByRole(AriaRole.Option, new() { Name = Currency, Exact = true });
        await ChosenCurrency.ClickAsync();
    }

    public async Task SelectAccountingMethodology(string Methodology)
    {
        await AccountingMethodology.ClickAsync();
        var methodology = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenMethodology = methodology.GetByRole(AriaRole.Option, new() { Name = Methodology, Exact = true });
        await ChosenMethodology.ClickAsync();
    }

    public async Task SelectClientIdentifierType(string Type)
    {
        await ClientIdentifierType.ClickAsync();
        var clientIdentifierType = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenClientIdentifierType = clientIdentifierType.GetByRole(AriaRole.Option, new() { Name = Type, Exact = true });
        await ChosenClientIdentifierType.ClickAsync();
    }

    public async Task EnterClientIdentifierValue(string Value)
    {
        await ClientIdentifierValue.FillAsync(Value);
        var ValueValue = await ClientIdentifierValue.InputValueAsync();
        StringAssert.Contains(ValueValue, Value);
    }

    public string GetFutureDate(int daysToAdd)
    {
        // "yyyy-MM-dd" ensures a 4-digit year, 2-digit month, and 2-digit day
        return DateTime.Now.AddDays(daysToAdd).ToString("yyyy-MM-dd");
    }
     public async Task ClickTaxResidencyDetailsTab()
    {
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Tax details" }).ClickAsync();
    }
    public async Task ClickOffPage()
    {
        await _page.ClickAsync("body");
    }
    
    public async Task BlurActiveElement()
    {
        await _page.Keyboard.PressAsync("Tab");
    }
    
    public async Task OpenRelationshipManagerModal()
    {
        await AssignRelationshipManagerButton.ClickAsync();
    }

    public async Task SelectRelationshipManagerName(string name)
    {
        await RelationshipManagerNameSelector.ClickAsync();
        var nameSelector = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenName = nameSelector.GetByRole(AriaRole.Option, new() { Name = name, Exact = true });
        await ChosenName.ClickAsync();
    }

    public async Task SelectRelationshipManagerRole(string role)
    {
        await RelationshipManagerRoleSelector.ClickAsync();
        var roleSelector = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenRole = roleSelector.GetByRole(AriaRole.Option, new() { Name = role, Exact = true });
        await ChosenRole.ClickAsync();
    }

    public async Task ClickAddRelationshipManagerButton()
    {
        await ModalAddButton.ClickAsync();
    }

    public async Task ClickDiscardButtonAsync()
    {
        await ModalDiscardRelationshipManager.ClickAsync();
    }

    public async Task ClickDeleteRelationshipManager()
    {
        await DeleteRelationshipManager.ClickAsync();
        await CofirmDeleteRelationshipManager.ClickAsync();
    }

    public async Task CancelRelationshipManagerDeletion()
    {
        await DeleteRelationshipManager.ClickAsync();
        await CancelDeleteRelationshipManager.ClickAsync();
    }

    public async Task ClickEditRelationshipManager()
    {
        await EditManagerButton.ClickAsync();
    }
    
    //Method to fill in client details
    public async Task FillClientDetailsGeneric()
    {
        await SelectIndividualOption("Private Client");
        await SelectTitle("Mrs");
        await EnterFirstNameAsync(TestDataGenerator.GetRandomFirstName());
        await EnterLastNameAsync(TestDataGenerator.GetRandomLastName());
        await SelectSuffix("CBE");
        await EnterDateOfBirth("1976-07-31");
        await SelectCountryOfBirth("Spain");
        await SelectCountryOfNationality("United Kingdom");
        await SelectHighRiskClient("No");
        await SelectPoliticallyExposed("No");
        await SelectBaseCurrency("GBP");
        await SelectAccountingMethodology("FIFO");
        //await DueDiligenceCheckbox.ClickAsync();
    }

    public async Task FillClientDetailsSpecific
    (
        string individualType, 
        string title, 
        string firstName, 
        string lastName, 
        string suffix, 
        string dob, 
        string countryOfBirth, 
        string countryOfNationality
    )
    {
        await SelectIndividualOption(individualType);
        await SelectTitle(title);
        await EnterFirstNameAsync(firstName);
        await EnterLastNameAsync(lastName);
        await SelectSuffix(suffix);
        await EnterDateOfBirth(dob);
        await SelectCountryOfBirth(countryOfBirth);
        await SelectCountryOfNationality(countryOfNationality);
        await DueDiligenceCheckbox.ClickAsync();
    }

    public async Task AddSingleRelationshipManagerPT()
    {
        var relationshipManagerName = TestDataGenerator.GetRandomRelationshipManager();
        await OpenRelationshipManagerModal();
        await SelectRelationshipManagerName(relationshipManagerName);
        await SelectRelationshipManagerRole("Advice Pods");
        await ClickAddRelationshipManagerButton();
    }

}