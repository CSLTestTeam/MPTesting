using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]
public class CSL124_CapturingHighRiskAndPEPRedJourney : BaseTest
{
    private ClientDetailsPage? _clientDetailsPage;
    private OnboardingPage? _onboardingPage;
    private ContactDetailsPage? _contactDetailsPage;
    private ReviewAndSubmitPage? _reviewAndSubmitPage;

    [TestInitialize]
    public async Task SetUp()
    {
        _clientDetailsPage = new ClientDetailsPage(Page);
        _onboardingPage = new OnboardingPage(Page);
        _contactDetailsPage = new ContactDetailsPage(Page);
        _reviewAndSubmitPage = new ReviewAndSubmitPage(Page);
    }

    [TestMethod]
    public async Task EmptySignOffDate()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.SelectHighRiskClient("Yes");
        await _clientDetailsPage!.SelectPoliticallyExposed("No");
        await _clientDetailsPage!.DueDiligenceCheckbox.ClickAsync();
        await _clientDetailsPage!.Next.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("The enhanced due diligence signed off date field is required when enhanced due diligence has been signed off.")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task FutureSignOffDate()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.SelectHighRiskClient("Yes");
        await _clientDetailsPage!.SelectPoliticallyExposed("No");
        await _clientDetailsPage!.DueDiligenceCheckbox.ClickAsync();
        await _clientDetailsPage!.EnterSignOffDate("2026-10-10");
        await _clientDetailsPage!.Next.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("The enhanced due diligence signed off date field must be a date in the past.")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task SubmitWithoutClickingCheckbox()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.SelectHighRiskClient("Yes");
        await _clientDetailsPage!.SelectPoliticallyExposed("No");
        await _clientDetailsPage!.Next.ClickAsync();
        await _clientDetailsPage!.Next.ClickAsync();
        await _contactDetailsPage!.FillContactDetailsGeneric();
        await _reviewAndSubmitPage!.ReviewAndSubmitLink.ClickAsync();
        await _reviewAndSubmitPage!.SubmitButton.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("We couldn't submit the proposal because some information is missing or incorrect. Please check the highlighted sections.")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task VerifyToastHighRiskYesPEPNo()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.SelectHighRiskClient("Yes");
        await _clientDetailsPage!.SelectPoliticallyExposed("No");
        await _clientDetailsPage!.Next.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Ensure MIS have been notified and any enhanced due-diligence documents have been confirmed and it's ok to proceed with client onboarding.")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ClickContinueOnToast()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.SelectHighRiskClient("Yes");
        await _clientDetailsPage!.SelectPoliticallyExposed("No");
        await _clientDetailsPage!.Next.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Ensure MIS have been notified and any enhanced due-diligence documents have been confirmed and it's ok to proceed with client onboarding.")).ToBeVisibleAsync();
        await _clientDetailsPage!.ToastContinueButton.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Heading, new() { Name = " Contact details" }).Locator("span")).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Ensure MIS have been notified and any enhanced due-diligence documents have been confirmed and it's ok to proceed with client onboarding.")).Not.ToBeVisibleAsync();
        await _clientDetailsPage!.Previous.ClickAsync();
        await _clientDetailsPage!.Next.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Ensure MIS have been notified and any enhanced due-diligence documents have been confirmed and it's ok to proceed with client onboarding.")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ClickCloseOnToast()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.SelectHighRiskClient("Yes");
        await _clientDetailsPage!.SelectPoliticallyExposed("No");
        await _clientDetailsPage!.Next.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Ensure MIS have been notified and any enhanced due-diligence documents have been confirmed and it's ok to proceed with client onboarding.")).ToBeVisibleAsync();
        await _clientDetailsPage!.ToastCloseButton.ClickAsync();
        await _clientDetailsPage!.Next.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Heading, new() { Name = " Contact details" }).Locator("span")).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Ensure MIS have been notified and any enhanced due-diligence documents have been confirmed and it's ok to proceed with client onboarding.")).Not.ToBeVisibleAsync();
        await _clientDetailsPage.Previous.ClickAsync();
        await _clientDetailsPage.Next.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Ensure MIS have been notified and any enhanced due-diligence documents have been confirmed and it's ok to proceed with client onboarding.")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ClickNextAfterToast()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.SelectHighRiskClient("Yes");
        await _clientDetailsPage!.SelectPoliticallyExposed("No");
        await _clientDetailsPage!.Next.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Ensure MIS have been notified and any enhanced due-diligence documents have been confirmed and it's ok to proceed with client onboarding.")).ToBeVisibleAsync();
        await _clientDetailsPage!.Next.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Heading, new() { Name = " Contact details" }).Locator("span")).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Ensure MIS have been notified and any enhanced due-diligence documents have been confirmed and it's ok to proceed with client onboarding.")).Not.ToBeVisibleAsync();
        await _clientDetailsPage!.Previous.ClickAsync();
        await _clientDetailsPage!.Next.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Ensure MIS have been notified and any enhanced due-diligence documents have been confirmed and it's ok to proceed with client onboarding.")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ClickingTabNameToProceed()
    {
        await _clientDetailsPage!.GoToWebsite();
        await _onboardingPage!.SelectIndividualClient();
        await _clientDetailsPage!.FillClientDetailsGeneric();
        await _clientDetailsPage!.SelectHighRiskClient("Yes");
        await _clientDetailsPage!.SelectPoliticallyExposed("No");
        await _clientDetailsPage!.ContactDetailsTab.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Ensure MIS have been notified and any enhanced due-diligence documents have been confirmed and it's ok to proceed with client onboarding.")).ToBeVisibleAsync();
        await _clientDetailsPage!.ContactDetailsTab.DispatchEventAsync("click");
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Heading, new() { Name = " Contact details" }).Locator("span")).ToBeVisibleAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Ensure MIS have been notified and any enhanced due-diligence documents have been confirmed and it's ok to proceed with client onboarding.")).Not.ToBeVisibleAsync();
        await _clientDetailsPage!.Previous.ClickAsync();
        await _clientDetailsPage!.Next.ClickAsync();
        await Expect(Page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByText("Ensure MIS have been notified and any enhanced due-diligence documents have been confirmed and it's ok to proceed with client onboarding.")).ToBeVisibleAsync();
    }
}