using DotNetEnv;
using PlaywrightTests.Helpers;

[assembly: DoNotParallelize]

[TestClass]
public class MSTestSettings
{
    [AssemblyInitialize]
    public static async Task AssemblyInit(TestContext context)
    {
        // Try loading .env from absolute path for reliability
        Env.Load("c:/Users/PaulDonegan/Multrees/Web.ClientOnboarding/PlaywrightTests/.env");

        // Log in once and save the auth state so every test can restore it
        // without performing a full login on each run.
        await AuthStateManager.InitializeAsync();
    }
}

