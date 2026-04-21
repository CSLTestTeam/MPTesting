// using Microsoft.Playwright;
// using static Microsoft.Playwright.Assertions;
// using PlaywrightTests.Pages;
// using DotNetEnv;

// namespace PlaywrightTests;

// [TestClass]
// public class authRunner : BaseTest
// {
//     private loginPage? _loginPage;
//     private OnboardingPage? _onboardingPage;

//     [TestInitialize]
//     public async Task SetUp()
//     {
//         _loginPage = new loginPage(Page);
//         _onboardingPage = new OnboardingPage(Page);
//     }

//     [TestMethod]
//     public async Task LogintoSite()
//     {
//        await _loginPage!.LoginToMultrees(Env.GetString("DASubmitter"), Env.GetString("DAS_PASSWORD"));
//        await Expect(_onboardingPage!.AddClientButton).ToBeVisibleAsync(new() { Timeout = 10_000 });
//     }
// }