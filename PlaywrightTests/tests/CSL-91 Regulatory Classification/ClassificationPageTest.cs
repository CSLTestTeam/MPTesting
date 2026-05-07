using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]
public class Regulatory_Classification : BaseTest
{
    private RegulatoryClassificationPage? _regulatoryClassificationPage;
    private OnboardingPage? _onboardingPage;
    private ClientDetailsPage? _clientDetailsPage;

    [TestInitialize]

    public async  Task SetUp()
    {
        _regulatoryClassificationPage = new RegulatoryClassificationPage(Page);
        _onboardingPage = new OnboardingPage(Page);
        _clientDetailsPage = new ClientDetailsPage(Page);
    }

    [TestMethod]

    public async Task RegulatoryClassificationTest()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectEntityClient();
        await _regulatoryClassificationPage!.RegulatoryClassificationTab.ClickAsync();
        await Expect(_regulatoryClassificationPage.EntityClassificationSelector).ToBeVisibleAsync();
    }

    [TestMethod]

    public async Task PassiveNFETest()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectEntityClient();
        await _regulatoryClassificationPage!.RegulatoryClassificationTab.ClickAsync();
        await _regulatoryClassificationPage!.SelectEntityClassification("Passive Non-Financial Entity (NFE)");
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Passive Non-Financial Entity" })).ToBeVisibleAsync();
        await Expect(_regulatoryClassificationPage!.CRSReportingSelector).ToBeVisibleAsync();
        await Expect(_regulatoryClassificationPage!.CRSControllingPersonResidesSelector).ToBeVisibleAsync();
    }

    [TestMethod]

    public async Task AddCRSControllingPersonModalDisplays()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectEntityClient();
        await _regulatoryClassificationPage!.RegulatoryClassificationTab.ClickAsync();
        await _regulatoryClassificationPage!.SelectEntityClassification("Passive Non-Financial Entity (NFE)");
        await _regulatoryClassificationPage!.SelectCRSReporting("Yes");
        await _regulatoryClassificationPage!.SelectCRSControllingPersonResides("Yes");
        await _regulatoryClassificationPage!.CRSControllingPersonButton.ClickAsync();
        await Page.WaitForTimeoutAsync(500);
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Heading, new() { Name = "Add CRS controlling person" })).ToBeVisibleAsync();
        await Expect(_regulatoryClassificationPage!.CPRoleSelector).ToBeVisibleAsync();
        await Expect(_regulatoryClassificationPage!.CPFirstNameInput).ToBeVisibleAsync();
        await Expect(_regulatoryClassificationPage!.CPLastNameInput).ToBeVisibleAsync();
        await Expect(_regulatoryClassificationPage!.CountryOfResidenceSelector).ToBeVisibleAsync();
        await Expect(_regulatoryClassificationPage!.TaxPayerIdentificationNumberInput).ToBeVisibleAsync();
        await Expect(_regulatoryClassificationPage!.AddressTypeSelector).ToBeVisibleAsync();
        await Expect(_regulatoryClassificationPage!.AddressLine1Input).ToBeVisibleAsync();
        await Expect(_regulatoryClassificationPage!.AddressLine2Input).ToBeVisibleAsync();
        await Expect(_regulatoryClassificationPage!.AddressLine3Input).ToBeVisibleAsync();
        await Expect(_regulatoryClassificationPage!.CityInput).ToBeVisibleAsync();
        await Expect(_regulatoryClassificationPage!.DiscardButton).ToBeVisibleAsync();
        await Expect(_regulatoryClassificationPage!.AddControllingPersonButton).ToBeVisibleAsync();
    }

    [TestMethod]

    public async Task AddCRSControllingPersonMandatoryFieldsValidation()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectEntityClient();
        await _regulatoryClassificationPage!.RegulatoryClassificationTab.ClickAsync();
        await _regulatoryClassificationPage!.SelectEntityClassification("Passive Non-Financial Entity (NFE)");
        await _regulatoryClassificationPage!.SelectCRSReporting("Yes");
        await _regulatoryClassificationPage!.SelectCRSControllingPersonResides("Yes");
        await _regulatoryClassificationPage!.CRSControllingPersonButton.ClickAsync();
        await Page.WaitForTimeoutAsync(500);
        await _regulatoryClassificationPage!.AddControllingPersonButton.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("The role code field is")).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("The first name field is")).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("The last name field is")).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("The country of tax residency")).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("The taxpayer identification")).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("The address type field is")).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("The address line 1 field is")).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("The address line 2 field is")).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("The country field is")).ToBeVisibleAsync();
    }
}