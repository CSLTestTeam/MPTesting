using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;
using PlaywrightTests.Helpers;

namespace PlaywrightTests;

[TestClass]
public class CSL21_AssignRelationshipManager : BaseTest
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

    public async Task AssignRelationshipManagerModalOpens()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.OpenRelationshipManagerModal();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByTestId("modal-header").Locator("div")).ToBeVisibleAsync();
    }

    [TestMethod]
    
    public async Task AddSingleRelationshipManager()
    {
        var relationshipManagerName = TestDataGenerator.GetRandomRelationshipManager();
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.OpenRelationshipManagerModal();
        await _clientDetailsPage!.SelectRelationshipManagerName(relationshipManagerName);
        await _clientDetailsPage!.SelectRelationshipManagerRole("Advice Pods");
        await _clientDetailsPage!.ClickAddRelationshipManagerButton();
        await Page.WaitForTimeoutAsync(2000);
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(relationshipManagerName)).ToBeVisibleAsync();
    }

    [TestMethod]

    public async Task DiscardRelationshipManager()
    {
        var relationshipManagerName = TestDataGenerator.GetRandomRelationshipManager();
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.OpenRelationshipManagerModal();
        await _clientDetailsPage!.SelectRelationshipManagerName(relationshipManagerName);
        await _clientDetailsPage!.SelectRelationshipManagerRole("Advice Pods");
        await _clientDetailsPage!.ClickDiscardButtonAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(relationshipManagerName)).Not.ToBeVisibleAsync();
    }

    [TestMethod]

    public async Task AddMultipleRelationshipManagers()
    {
        var relationshipManagerName1 = TestDataGenerator.GetRandomRelationshipManager();
        var relationshipManagerName2 = TestDataGenerator.GetRandomRelationshipManager();
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.OpenRelationshipManagerModal();
        await _clientDetailsPage!.SelectRelationshipManagerName(relationshipManagerName1);
        await _clientDetailsPage!.SelectRelationshipManagerRole("Advice Pods");
        await _clientDetailsPage!.ClickAddRelationshipManagerButton();
        await Page.WaitForTimeoutAsync(2000);
        await _clientDetailsPage!.OpenRelationshipManagerModal();
        await _clientDetailsPage!.SelectRelationshipManagerName(relationshipManagerName2);
        await _clientDetailsPage!.SelectRelationshipManagerRole("Customer Relationship Manager");
        await _clientDetailsPage!.ClickAddRelationshipManagerButton();
        await Page.WaitForTimeoutAsync(2000);
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(relationshipManagerName2)).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(relationshipManagerName1)).ToBeVisibleAsync();
    }

    [TestMethod]

    public async Task DeleteAddedRelationshipManager()
    {
        var relationshipManagerName = TestDataGenerator.GetRandomRelationshipManager();
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.OpenRelationshipManagerModal();
        await _clientDetailsPage!.SelectRelationshipManagerName(relationshipManagerName);
        await _clientDetailsPage!.SelectRelationshipManagerRole("Advice Pods");
        await _clientDetailsPage!.ClickAddRelationshipManagerButton();
        await Page.WaitForTimeoutAsync(2000);
        await _clientDetailsPage!.ClickDeleteRelationshipManager();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText(relationshipManagerName)).Not.ToBeVisibleAsync();
    }

    [TestMethod]

    public async Task EditAddedRelationshipManager()
    {
        var relationshipManagerName = TestDataGenerator.GetRandomRelationshipManager();
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.OpenRelationshipManagerModal();
        await _clientDetailsPage!.SelectRelationshipManagerName(relationshipManagerName);
        await _clientDetailsPage!.SelectRelationshipManagerRole("Advice Pods");
        await _clientDetailsPage!.ClickAddRelationshipManagerButton();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listitem, new() { Name = "Advice Pods" })).ToBeVisibleAsync();
        await Page.WaitForTimeoutAsync(1000);
        await _clientDetailsPage!.ClickEditRelationshipManager();
        await _clientDetailsPage!.SelectRelationshipManagerRole("Customer Relationship Manager");
        await Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Update relationship manager" }).ClickAsync();
        await Page.WaitForTimeoutAsync(1000);
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listitem, new() { Name = "Customer Relationship Manager" })).ToBeVisibleAsync();
    }   
}