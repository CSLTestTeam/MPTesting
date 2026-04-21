using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Pages;

namespace PlaywrightTests;

[TestClass]
public class CSL23_PostalAddressGreenJourney : BaseTest
{
    private ClientDetailsPage? _clientDetailsPage;
    private OnboardingPage? _onboardingPage;
    private ContactDetailsPage? _contactDetailsPage;

    [TestInitialize]
    public async Task SetUp()
    {
        _clientDetailsPage = new ClientDetailsPage(Page);
        _onboardingPage = new OnboardingPage(Page);
        _contactDetailsPage = new ContactDetailsPage(Page);
    }

    [TestMethod]
    public async Task PostalAddressValidInputs()
    {
        await _clientDetailsPage!.GoToWebsite();
        await Page!.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _onboardingPage!.AddClientButton.ClickAsync();
        await _onboardingPage.IndividualButton.ClickAsync();
        //Fill in Client Details Page
        await _clientDetailsPage.FillClientDetailsGeneric();
        await _clientDetailsPage.Next.ClickAsync();
        //Fill in Contact Details Page
        await _contactDetailsPage!.SelectPostalAddressType("Accountant");
        await Expect(_contactDetailsPage.PostalAddressType).ToContainTextAsync("Accountant");
        await _contactDetailsPage.EnterPostalAddressLine1("123 Baker Street");
        await Expect(_contactDetailsPage.PostalAddressLine1).ToHaveValueAsync("123 Baker Street");
        await _contactDetailsPage.EnterPostalAddressLine2("Apt 4B");
        await Expect(_contactDetailsPage.PostalAddressLine2).ToHaveValueAsync("Apt 4B");
        await _contactDetailsPage.EnterPostalAddressLine3("Building 5");
        await Expect(_contactDetailsPage.PostalAddressLine3).ToHaveValueAsync("Building 5");
        await _contactDetailsPage.EnterPostalAddressCityTown("London");
        await Expect(_contactDetailsPage.PostalAddressCityTown).ToHaveValueAsync("London");
        await _contactDetailsPage.EnterPostalAddressCounty("Greater London");
        await Expect(_contactDetailsPage.PostalAddressCounty).ToHaveValueAsync("Greater London");
        await _contactDetailsPage.EnterPostalAddressPostcode("SW1A 1AA");
        await Expect(_contactDetailsPage.PostalAddressPostcode).ToHaveValueAsync("SW1A 1AA");
        await _contactDetailsPage.SelectPostalAddressCountry("United Kingdom (GB)");
        await Expect(_contactDetailsPage.PostalAddressCountry).ToContainTextAsync("United Kingdom (GB)");
        await _contactDetailsPage.ClickPostalSameAsResidentialCheckbox();
        await Expect(_contactDetailsPage.PostalSameAsResidentialCheckbox).Not.ToBeCheckedAsync();
        await _contactDetailsPage.SelectResidentialAddressType("Accountant");
        await Expect(_contactDetailsPage.ResidentialAddressType).ToContainTextAsync("Accountant");
        await _contactDetailsPage.EnterResidentialAddressLine1("123 Baker Street");
        await Expect(_contactDetailsPage.ResidentialAddressLine1).ToHaveValueAsync("123 Baker Street");
        await _contactDetailsPage.EnterResidentialAddressLine2("Apt 4B");
        await Expect(_contactDetailsPage.ResidentialAddressLine2).ToHaveValueAsync("Apt 4B");
        await _contactDetailsPage.EnterResidentialAddressLine3("Building 5");
        await Expect(_contactDetailsPage.ResidentialAddressLine3).ToHaveValueAsync("Building 5");
        await _contactDetailsPage.EnterResidentialAddressCityTown("London");
        await Expect(_contactDetailsPage.ResidentialAddressCityTown).ToHaveValueAsync("London");
        await _contactDetailsPage.EnterResidentialAddressCounty("Greater London");
        await Expect(_contactDetailsPage.ResidentialAddressCounty).ToHaveValueAsync("Greater London");
        await _contactDetailsPage.EnterResidentialAddressPostcode("SW1A 1AA");
        await Expect(_contactDetailsPage.ResidentialAddressPostcode).ToHaveValueAsync("SW1A 1AA");
        await _contactDetailsPage.SelectResidentialAddressCountry("United Kingdom (GB)");
        await Expect(_contactDetailsPage.ResidentialAddressCountry).ToContainTextAsync("United Kingdom (GB)");
        await _contactDetailsPage.EnterEmail("michael.jordan@example.com");
        await Expect(_contactDetailsPage.Email).ToHaveValueAsync("michael.jordan@example.com");
        await _contactDetailsPage.SelectPhoneType("Mobile");
        await Expect(_contactDetailsPage.PhoneType).ToContainTextAsync("Mobile");
        await _contactDetailsPage.EnterInternationalCode("+44");
        await Expect(_contactDetailsPage.InternationalCode).ToHaveValueAsync("+44");
        await _contactDetailsPage.EnterAreaCode("20");
        await Expect(_contactDetailsPage.AreaCode).ToHaveValueAsync("20");
        await _contactDetailsPage.EnterPhoneNumber("7890123456");
        await Expect(_contactDetailsPage.PhoneNumber).ToHaveValueAsync("7890123456");
    }
}
