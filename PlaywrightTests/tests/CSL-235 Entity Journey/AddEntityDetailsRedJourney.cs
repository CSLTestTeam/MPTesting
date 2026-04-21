using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]
public class CSL235_EntityDetailsRedJourney : BaseTest
{
    private EntityDetailsPage? _entityDetailsPage;
    private OnboardingPage? _onboardingPage;
    private ClientDetailsPage? _clientDetailsPage;


    [TestInitialize]
    public async Task SetUp()
    {
        _entityDetailsPage = new EntityDetailsPage(Page);
        _onboardingPage = new OnboardingPage(Page);
        _clientDetailsPage = new ClientDetailsPage(Page);
    }

    [TestMethod]

    public async Task EmptyRequiredFiledsValidation()
    {
        await _clientDetailsPage!.GoToWebsite();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage.EntityButton.ClickAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Save as Draft" }).ClickAsync();
        await Expect(Page.GetByText("The client type field is required.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("The legal structure field is required.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("The entity name field is required.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("The legal structure field is required.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("The registration number field is required.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("The date of incorporation field is required.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("The country of incorporation field is required.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("The base currency code field is required.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("The accounting methodology code field is required.")).ToBeVisibleAsync();
    }

    [TestMethod]

    public async Task EntityNameBoundaryFieldValidation()
    {
        await _clientDetailsPage!.GoToWebsite();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage.EntityButton.ClickAsync();
        await _entityDetailsPage!.InputEntityName("qwertyuiopasdfghjklmnbvcxzasdfghjklpoiuytrewqasdfghjklmnbvcxzasdfghjklpoiuytrewqasdfghjklmnbvcxzasdfghjklopiutehdkfgbasgwjtondmfiugntroendyanfetingmfiornasdgetshtnyfgiu");
        await _entityDetailsPage.UnfocusElement();
        await Expect(Page.GetByText("The entity name field must be between 1 and 150 characters.")).ToBeVisibleAsync();
    }

    [TestMethod]

    public async Task RegistrationNumberBoundaryFieldValidation()
    {
        await _clientDetailsPage!.GoToWebsite();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage.EntityButton.ClickAsync();
        await _entityDetailsPage!.InputRegNumber("2456135656667777777777777");
        await _entityDetailsPage.UnfocusElement();
        await Expect(Page.GetByText("The registration number field must be between 1 and 20 characters.")).ToBeVisibleAsync();
    }

    [TestMethod]

    public async Task LegalEntityIdentifierBoundaryFieldValidation()
    {
        await _clientDetailsPage!.GoToWebsite();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage.EntityButton.ClickAsync();
        await _entityDetailsPage!.EntityTypeSelector.FillAsync("1234567890123456789012345678901234567890123456789012345678901234");
        await _entityDetailsPage.UnfocusElement();
        await Expect(Page.GetByText("The legal entity identifier field must be between 1 and 20 characters.")).ToBeVisibleAsync();
    }
}