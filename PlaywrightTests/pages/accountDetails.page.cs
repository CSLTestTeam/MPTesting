using Microsoft.Playwright;

namespace PlaywrightTests.Pages;

public class AccountDetailsPage
{
    private readonly IPage _page;

    public AccountDetailsPage(IPage page)
    {
        _page = page;
    }

    //Selectors
    public ILocator AddInvestmentAccountButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = " Investment account" });
    public ILocator AccountType => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_investmentAccountFormModel.TypeCode\"]");
    public ILocator AccountName => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Textbox, new() { Name = "Enter account name" });
    public ILocator ManagementType => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_investmentAccountFormModel.ManagementTypeCode\"]");
    public ILocator MIFIDReportable => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_investmentAccountFormModel.IsMifidReportable\"]");
    public ILocator TaxPackRequired => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_investmentAccountFormModel.IsTaxPackRequired\"]");
    public ILocator ContractNotes => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_investmentAccountFormModel.IsClientContractNotesStatus\"]");
    public ILocator ClientCommissionBand => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_investmentAccountFormModel.ClientCommissionBandCode\"]");
    public ILocator CashAccountType => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_investmentAccountFormModel.CashAccountTypeCode\"]");
    public ILocator Currencies => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_investmentAccountFormModel.AdditionalCashAccountCurrencyCodes\"]");
    public ILocator CorporateActionsRepatriation => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_investmentAccountFormModel.CapitalCorporateActionRepatriation\"]");
    public ILocator IncomeRepatriation => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_investmentAccountFormModel.IncomeRepatriation\"]");
    public ILocator DeleteInvestmentAccountButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("i[class='leading-0 bi bi-trash text-multrees-primary-70']");
    public ILocator EditInvestmentAccountButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("i[class='leading-0 bi bi-pencil text-multrees-primary-70']");
    public ILocator ModalCancelButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Cancel" });
    public ILocator ModalConfirmButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Delete" }).Nth(1);
    public ILocator IsCommissionApplicableCheckBox => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Checkbox, new() { Name = "Is Client Commission Band" });
    public ILocator CommissionBandSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_investmentAccountFormModel.ClientCommissionBandCode\"]");
    public ILocator CustodyGroupSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name=\"_investmentAccountFormModel.CustodyGroupId\"]");
    //Methods

    public async Task GotoAccountDetailsTab()
    {
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Account details" }).ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
    public async Task ClickAddInvestmentAccountButtonAsync()
    {
        await AddInvestmentAccountButton.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task SelectAccountTypeAsync(string accountType)
    {
        await AccountType.ClickAsync();
        await _page.WaitForTimeoutAsync(2000);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = accountType, Exact = true }).ClickAsync();
    }

    public async Task SelectManagementTypeAsync(string managementType)
    {
        await ManagementType.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = managementType, Exact = true }).ClickAsync();
    }

    public async Task SelectMIFIDReportableAsync(string mifidReportable)
    {
        await MIFIDReportable.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = mifidReportable}).ClickAsync();
    }

    public async Task SelectTaxPackRequiredAsync(string taxPackRequired)
    {
        await TaxPackRequired.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = taxPackRequired }).ClickAsync();
    }

    public async Task SelectContractNotesAsync(string contractNotes)
    {
        await ContractNotes.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = contractNotes }).ClickAsync();
    }

    public async Task SelectClientCommissionBandAsync(string clientCommissionBand)
    {
        await ClientCommissionBand.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = clientCommissionBand }).ClickAsync();
    }

    public async Task SelectCashAccountTypeAsync(string cashAccountType)
    {
        await CashAccountType.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = cashAccountType }).ClickAsync();
    }

    public async Task SelectCurrenciesAsync(string currencies)
    {
        await Currencies.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = currencies }).ClickAsync();
        await _page.Keyboard.PressAsync("Enter");
    }

    public async Task SelectCorporateActionsRepatriationAsync(string corporateActionsRepatriation)
    {
        await CorporateActionsRepatriation.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = corporateActionsRepatriation }).ClickAsync();
    }

    public async Task SelectIncomeRepatriationAsync(string incomeRepatriation)
    {
        await IncomeRepatriation.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = incomeRepatriation }).ClickAsync();
    }

    public async Task SelectCustodyGroup(string custodyGroup)
    {
        await CustodyGroupSelector.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = custodyGroup, Exact = true }).ClickAsync();
    }

    public async Task InputAccountNameAsync(string accountName)
    {
        await AccountName.FillAsync(accountName);
    }

    public async Task CreateInvestmentAccountAsync
    (
        string accountType,
        string accountName, 
        string managementType, 
        string taxPackRequired, 
        string cashAccountType, 
        string currencies, 
        string corporateActionsRepatriation, 
        string incomeRepatriation
    
    )
    {
        await GotoAccountDetailsTab();
        await ClickAddInvestmentAccountButtonAsync();
        await SelectAccountTypeAsync(accountType);
        await _page.WaitForTimeoutAsync(1000);
        await InputAccountNameAsync(accountName);
        await SelectManagementTypeAsync(managementType);
        await SelectTaxPackRequiredAsync(taxPackRequired);
        await SelectCashAccountTypeAsync(cashAccountType);
        await _page.Keyboard.PressAsync("Enter");
        await SelectCurrenciesAsync(currencies);
        await SelectCorporateActionsRepatriationAsync(corporateActionsRepatriation);
        await SelectIncomeRepatriationAsync(incomeRepatriation);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Add investment account" }).ClickAsync();
    }

    public async Task CreateNewISAAccountAsync
    (
        string accountType,
        string accountName,
        string managementType, 
        string taxPackRequired
       
    )
    {
        await GotoAccountDetailsTab();
        await ClickAddInvestmentAccountButtonAsync();
        await SelectAccountTypeAsync(accountType);
        await InputAccountNameAsync(accountName);
        await SelectManagementTypeAsync(managementType);
        await SelectTaxPackRequiredAsync(taxPackRequired);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Add investment account" }).ClickAsync();
    }

    public async Task DeleteInvestmentAccountAsync()
    {
        await DeleteInvestmentAccountButton.ClickAsync();
        await ModalConfirmButton.ClickAsync();
    }

    public async Task EditInvestmentAccountAsync(
       
        string newAccountName, 
        string newManagementType 
    )
    {
        await EditInvestmentAccountButton.ClickAsync();
        await AccountName.FillAsync(newAccountName);
        await SelectManagementTypeAsync(newManagementType);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Update investment account" }).ClickAsync();
    }   

    public async Task CheckCommissionBox()
    {
        await IsCommissionApplicableCheckBox.CheckAsync();
    }

    public async Task SelectCommissionBand(string commissionBand)
    {
        await CommissionBandSelector.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = commissionBand }).ClickAsync();
    }

    public async Task AddPostInvestmentAccountAsync
    (
        string accountType,
        string accountName, 
        string managementType,
        string custodyGroup, 
        string taxPackRequired, 
        string cashAccountType, 
        string currencies, 
        string corporateActionsRepatriation, 
        string incomeRepatriation
    
    )
    {
        await SelectAccountTypeAsync(accountType);
        await _page.WaitForTimeoutAsync(1000);
        await InputAccountNameAsync(accountName);
        await SelectManagementTypeAsync(managementType);
        await SelectCustodyGroup(custodyGroup);
        await SelectTaxPackRequiredAsync(taxPackRequired);
        await SelectCashAccountTypeAsync(cashAccountType);
        await SelectCurrenciesAsync(currencies);
        await _page.Keyboard.PressAsync("Enter");
        await SelectCorporateActionsRepatriationAsync(corporateActionsRepatriation);
        await SelectIncomeRepatriationAsync(incomeRepatriation);
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Add investment account" }).ClickAsync();
    }
}