using Microsoft.Playwright;
using DotNetEnv;

namespace PlaywrightTests.Pages;

public class ContactDetailsPage
{
    private readonly Microsoft.Playwright.IPage _page;
   
    public ContactDetailsPage(Microsoft.Playwright.IPage page)
    {
        _page = page;
    }

    //Selectors
    public ILocator PostalAddressType => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name='PostalAddressFormModel.TypeCode']");
    public ILocator PostalAddressLine1 => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='PostalAddressFormModel.Line1']");
    public ILocator PostalAddressLine2 => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='PostalAddressFormModel.Line2']");
    public ILocator PostalAddressLine3 => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='PostalAddressFormModel.Line3']");
    public ILocator PostalAddressCityTown => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='PostalAddressFormModel.CityTown']");
    public ILocator PostalAddressCounty => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='PostalAddressFormModel.County']");
    public ILocator PostalAddressPostcode => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='PostalAddressFormModel.Postcode']");
    public ILocator PostalAddressCountry => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name='PostalAddressFormModel.CountryCode']");
    public ILocator PostalSameAsResidentialCheckbox => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='PostalSameAsResidential']");
    public ILocator Email => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='ContactDetailsFormModel.EmailAddress']");
    public ILocator PhoneType => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name='ContactDetailsFormModel.PhoneNumberDetails.PhoneNumberTypeCode']");
    public ILocator InternationalCode => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='ContactDetailsFormModel.PhoneNumberDetails.InternationalDialingCode']");
    public ILocator AreaCode => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='ContactDetailsFormModel.PhoneNumberDetails.AreaCode']");
    public ILocator PhoneNumber => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='ContactDetailsFormModel.PhoneNumberDetails.PhoneNumber']");
    public ILocator ResidentialAddressType => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name='ResidentialAddressFormModel.TypeCode']");
    public ILocator ResidentialAddressLine1 => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='ResidentialAddressFormModel.Line1']");
    public ILocator ResidentialAddressLine2 => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='ResidentialAddressFormModel.Line2']");
    public ILocator ResidentialAddressLine3 => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='ResidentialAddressFormModel.Line3']");
    public ILocator ResidentialAddressCityTown => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='ResidentialAddressFormModel.CityTown']");
    public ILocator ResidentialAddressCounty => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='ResidentialAddressFormModel.County']");
    public ILocator ResidentialAddressPostcode => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("input[name='ResidentialAddressFormModel.Postcode']");
    public ILocator ResidentialAddressCountry => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[name='ResidentialAddressFormModel.CountryCode']");
    public ILocator Next => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Next" });
   

    //Methods
    public async Task ClickNext()
    {
        await Next.ClickAsync();
    }
    public async Task SelectPostalAddressType(string addressType)
    {
        await PostalAddressType.ScrollIntoViewIfNeededAsync();
        await PostalAddressType.ClickAsync();
        await Task.Delay(300); // Wait for dropdown to render
        var listbox = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        var option = listbox.GetByRole(AriaRole.Option, new() { Name = addressType, Exact = true });
        await option.EvaluateAsync("el => el.click()");
    }

    public async Task EnterPostalAddressLine1(string addressLine1)
    {
        await PostalAddressLine1.FillAsync(addressLine1);
        var AddressLine1Value = await PostalAddressLine1.InputValueAsync();
        StringAssert.Contains(AddressLine1Value, addressLine1);
    }

    public async Task EnterPostalAddressLine2(string addressLine2)
    {
        await PostalAddressLine2.FillAsync(addressLine2);
        var AddressLine2Value = await PostalAddressLine2.InputValueAsync();
        StringAssert.Contains(AddressLine2Value, addressLine2);
    }

    public async Task EnterPostalAddressLine3(string addressLine3)
    {
        await PostalAddressLine3.FillAsync(addressLine3);
        var AddressLine3Value = await PostalAddressLine3.InputValueAsync();
        StringAssert.Contains(AddressLine3Value, addressLine3);
    }

    public async Task EnterPostalAddressCityTown(string cityTown)
    {
        await PostalAddressCityTown.FillAsync(cityTown);
        var CityTownValue = await PostalAddressCityTown.InputValueAsync();
        StringAssert.Contains(CityTownValue, cityTown);
    }

    public async Task EnterPostalAddressCounty(string county)
    {
        await PostalAddressCounty.FillAsync(county);
        var CountyValue = await PostalAddressCounty.InputValueAsync();
        StringAssert.Contains(CountyValue, county);
    }

    public async Task EnterPostalAddressPostcode(string postcode)
    {
        await PostalAddressPostcode.FillAsync(postcode);
        var PostcodeValue = await PostalAddressPostcode.InputValueAsync();
        StringAssert.Contains(PostcodeValue, postcode);
    }

    public async Task SelectPostalAddressCountry(string country)
    {
        await PostalAddressCountry.ScrollIntoViewIfNeededAsync();
        await PostalAddressCountry.ClickAsync();
        var typebox = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenCountry = typebox.GetByRole(AriaRole.Option, new() { Name = country, Exact = true });
        await ChosenCountry.ClickAsync();
    }

    public async Task ClickPostalSameAsResidentialCheckbox()
    {
        await PostalSameAsResidentialCheckbox.ClickAsync();
    }

    public async Task EnterEmail(string email)
    {
        await Email.FillAsync(email);
        var EmailValue = await Email.InputValueAsync();
        StringAssert.Contains(EmailValue, email);
    }

    public async Task SelectPhoneType(string phoneType)
    {
        await PhoneType.ClickAsync();
        var typebox = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenPhoneType = typebox.GetByRole(AriaRole.Option, new() { Name = phoneType, Exact = true });
        await ChosenPhoneType.ClickAsync();
    }

    public async Task EnterInternationalCode(string internationalCode)
    {
        await InternationalCode.FillAsync(internationalCode);
        var InternationalCodeValue = await InternationalCode.InputValueAsync();
        StringAssert.Contains(InternationalCodeValue, internationalCode);
    }

    public async Task EnterAreaCode(string areaCode)
    {
        await AreaCode.FillAsync(areaCode);
        var AreaCodeValue = await AreaCode.InputValueAsync();
        StringAssert.Contains(AreaCodeValue, areaCode);
    }

    public async Task EnterPhoneNumber(string phoneNumber)
    {
        await PhoneNumber.FillAsync(phoneNumber);
        var PhoneNumberValue = await PhoneNumber.InputValueAsync();
        StringAssert.Contains(PhoneNumberValue, phoneNumber);
    }

    public async Task SelectResidentialAddressType(string addressType)
    {
        await ResidentialAddressType.ScrollIntoViewIfNeededAsync();
        await ResidentialAddressType.ClickAsync();
        await Task.Delay(300); // Wait for dropdown to render
        var listbox = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        var option = listbox.GetByRole(AriaRole.Option, new() { Name = addressType, Exact = true });
        await option.EvaluateAsync("el => el.click()");
    }

    public async Task EnterResidentialAddressLine1(string addressLine1)
    {
        await ResidentialAddressLine1.FillAsync(addressLine1);
        var AddressLine1Value = await ResidentialAddressLine1.InputValueAsync();
        StringAssert.Contains(AddressLine1Value, addressLine1);
    }

    public async Task EnterResidentialAddressLine2(string addressLine2)
    {
        await ResidentialAddressLine2.FillAsync(addressLine2);
        var AddressLine2Value = await ResidentialAddressLine2.InputValueAsync();
        StringAssert.Contains(AddressLine2Value, addressLine2);
    }

    public async Task EnterResidentialAddressLine3(string addressLine3)
    {
        await ResidentialAddressLine3.FillAsync(addressLine3);
        var AddressLine3Value = await ResidentialAddressLine3.InputValueAsync();
        StringAssert.Contains(AddressLine3Value, addressLine3);
    }

    public async Task EnterResidentialAddressCityTown(string cityTown)
    {
        await ResidentialAddressCityTown.FillAsync(cityTown);
        var CityTownValue = await ResidentialAddressCityTown.InputValueAsync();
        StringAssert.Contains(CityTownValue, cityTown);
    }

    public async Task EnterResidentialAddressCounty(string county)
    {
        await ResidentialAddressCounty.FillAsync(county);
        var CountyValue = await ResidentialAddressCounty.InputValueAsync();
        StringAssert.Contains(CountyValue, county);
    }

    public async Task EnterResidentialAddressPostcode(string postcode)
    {
        await ResidentialAddressPostcode.FillAsync(postcode);
        var PostcodeValue = await ResidentialAddressPostcode.InputValueAsync();
        StringAssert.Contains(PostcodeValue, postcode);
    }

    public async Task SelectResidentialAddressCountry(string country)
    {
        await ResidentialAddressCountry.ScrollIntoViewIfNeededAsync();
        await ResidentialAddressCountry.ClickAsync();
        var typebox = _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox);
        ILocator ChosenCountry = typebox.GetByRole(AriaRole.Option, new() { Name = country, Exact = true });
        await ChosenCountry.ClickAsync();
    }

    public async Task ContactDetailsNextPage()
    {
        await Next.ClickAsync();
    }

    public async Task ClickOffPage()
    {
        await _page.ClickAsync("body");
    }
    
    public async Task BlurActiveElement()
    {
        await _page.Keyboard.PressAsync("Tab");
    }
    
    public async Task FillContactDetailsGeneric(){
        await SelectPostalAddressType("Accountant");
        await EnterPostalAddressLine1("123 Baker Street");
        await EnterPostalAddressLine2("Apt 4B");
        await EnterPostalAddressLine3("Building 5");
        await EnterPostalAddressCityTown("London");
        await EnterPostalAddressCounty("Greater London");
        await EnterPostalAddressPostcode("SW1A 1AA");
        await SelectPostalAddressCountry("United Kingdom");
        await EnterEmail("michael.jordan@example.com");
        await SelectPhoneType("Mobile");
        await EnterInternationalCode("+44");
        await EnterAreaCode("20");
        await EnterPhoneNumber("7890123456");
    }

    public async Task FillContactDetailsWithResidentialAddressGeneric(){
        await SelectPostalAddressType("Accountant");
        await EnterPostalAddressLine1("123 Baker Street");
        await EnterPostalAddressLine2("Apt 4B");
        await EnterPostalAddressLine3("Building 5");
        await EnterPostalAddressCityTown("London");
        await EnterPostalAddressCounty("Greater London");
        await EnterPostalAddressPostcode("SW1A 1AA");
        await SelectPostalAddressCountry("United Kingdom");
        await ClickPostalSameAsResidentialCheckbox();
        await EnterEmail("michael.jordan@example.com");
        await _page.WaitForTimeoutAsync(500); // Wait for residential address fields to potentially auto-populate
        await SelectPhoneType("Home");
        await EnterInternationalCode("+44");
        await EnterAreaCode("20");
        await EnterPhoneNumber("7890123456");
        await SelectResidentialAddressType("Home");
        await EnterResidentialAddressLine1("456 Elm Street");
        await EnterResidentialAddressLine2("Suite 12");
        await EnterResidentialAddressLine3("Building 9");
        await EnterResidentialAddressCityTown("Manchester");
        await EnterResidentialAddressCounty("Greater Manchester");
        await EnterResidentialAddressPostcode("M1 2AB");
        await SelectResidentialAddressCountry("United Kingdom");
    }

    public async Task FillContactDetailsWithResidentialAddressGenericEntityPT(){
        await SelectPostalAddressType("Accountant");
        await EnterPostalAddressLine1("123 Baker Street");
        await EnterPostalAddressLine2("Apt 4B");
        await EnterPostalAddressLine3("Building 5");
        await EnterPostalAddressCityTown("London");
        await EnterPostalAddressCounty("Greater London");
        await EnterPostalAddressPostcode("SW1A 1AA");
        await SelectPostalAddressCountry("United Kingdom");
        await EnterEmail("michael.jordan@example.com");
        await SelectPhoneType("Home");
        await EnterInternationalCode("+44");
        await EnterAreaCode("20");
        await EnterPhoneNumber("7890123456");
    }

    public async Task FillContactDetailsSpecific(string postalLine1, string postalLine2, string postalLine3, string cityTown, string county, string postcode, string email, string internationalCode, string areaCode, string phoneNumber){
        await SelectPostalAddressType("Accountant");
        await EnterPostalAddressLine1(postalLine1);
        await EnterPostalAddressLine2(postalLine2);
        await EnterPostalAddressLine3(postalLine3);
        await EnterPostalAddressCityTown(cityTown);
        await EnterPostalAddressCounty(county);
        await EnterPostalAddressPostcode(postcode);
        await SelectPostalAddressCountry("United Kingdom");
        await EnterEmail(email);
        await SelectPhoneType("Mobile");
        await EnterInternationalCode(internationalCode);
        await EnterAreaCode(areaCode);
        await EnterPhoneNumber(phoneNumber);
    }
    
}
