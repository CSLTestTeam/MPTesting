using Microsoft.Extensions.Configuration;
using System.IO;

namespace PlaywrightTests.Helpers;

public class TestConfig
{
    private static IConfiguration _configuration = null!;
    private static TestConfig _instance = null!;
    private static readonly object _lock = new object();

    public TestConfig()
    {
        _configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true)
            .Build();
    }

    public static TestConfig Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    _instance ??= new TestConfig();
                }
            }
            return _instance;
        }
    }

    public string BaseUrl => _configuration["TestSettings:BaseUrl"] ?? string.Empty;
    public int DefaultTimeout => int.Parse(_configuration["TestSettings:Timeouts:DefaultTimeout"] ?? "30000");
    public int NavigationTimeout => int.Parse(_configuration["TestSettings:Timeouts:NavigationTimeout"] ?? "30000");
    public string BrowserType => _configuration["TestSettings:Browser:Type"] ?? string.Empty;
    public bool Headless => bool.Parse(_configuration["TestSettings:Browser:Headless"] ?? "true");
    public int SlowMo => int.Parse(_configuration["TestSettings:Browser:SlowMo"] ?? "0");
    public int ViewPortWidth => int.Parse(_configuration["TestSettings:Browser:ViewPort:Width"] ?? "1920");
    public int ViewPortHeight => int.Parse(_configuration["TestSettings:Browser:ViewPort:Height"] ?? "1080");
    public bool TakeScreenshotOnFailure => bool.Parse(_configuration["TestSettings:Screenshots:TakeOnFailure"] ?? "false");
    public string ScreenshotDirectory => _configuration["TestSettings:Screenshots:Directory"] ?? string.Empty;

    // Test Data Properties
    public class ClientData
    {
        public string Title { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string DateOfBirth { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
    }

    public class ContactData
    {
        public string AddressLine1 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PostCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
    }

    public ClientData DefaultClient => new ClientData
    {
        Title = _configuration["TestSettings:TestData:ClientDetails:DefaultClient:Title"] ?? string.Empty,
        FirstName = _configuration["TestSettings:TestData:ClientDetails:DefaultClient:FirstName"] ?? string.Empty,
        LastName = _configuration["TestSettings:TestData:ClientDetails:DefaultClient:LastName"] ?? string.Empty,
        DateOfBirth = _configuration["TestSettings:TestData:ClientDetails:DefaultClient:DateOfBirth"] ?? string.Empty,
        Nationality = _configuration["TestSettings:TestData:ClientDetails:DefaultClient:Nationality"] ?? string.Empty
    };

    public ContactData DefaultContact => new ContactData
    {
        AddressLine1 = _configuration["TestSettings:TestData:ContactDetails:DefaultAddress:AddressLine1"] ?? string.Empty,
        City = _configuration["TestSettings:TestData:ContactDetails:DefaultAddress:City"] ?? string.Empty,
        PostCode = _configuration["TestSettings:TestData:ContactDetails:DefaultAddress:PostCode"] ?? string.Empty,
        Country = _configuration["TestSettings:TestData:ContactDetails:DefaultAddress:Country"] ?? string.Empty,
        PhoneNumber = _configuration["TestSettings:TestData:ContactDetails:DefaultAddress:PhoneNumber"] ?? string.Empty
    };
}