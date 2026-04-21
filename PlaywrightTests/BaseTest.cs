using Microsoft.Playwright;
using PlaywrightTests.Helpers;
using System.Net;

using System.Diagnostics;
namespace PlaywrightTests;


/// <summary>
/// Base class for all test classes.
/// Sets up a pre-authenticated browser context using the storage state
/// captured once by AuthStateManager during AssemblyInitialize, so
/// individual tests never need to perform a login themselves.
///
/// Usage:
///   [TestClass]
///   public class MyTest : BaseTest
///   {
///       [TestMethod]
///       public async Task MyScenario()
///       {
///           await Page.GotoAsync(...)
///       }
///   }
///
/// Override OnSetUpAsync() / OnTearDownAsync() for test-class-specific
/// setup/teardown without losing the base auth initialisation.
/// </summary>
[TestClass]
public abstract class BaseTest
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _context;

    protected IPage Page { get; private set; } = null!;
     public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public async Task SetUpAsync()
    {
        _playwright = await Playwright.CreateAsync();

        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = TestConfig.Instance.Headless,
            SlowMo = TestConfig.Instance.SlowMo
        });

        // Restore the saved session — no login round-trip needed
        _context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            StorageStatePath = AuthStateManager.StorageStatePath,
            ViewportSize = new ViewportSize
            {
                Width = TestConfig.Instance.ViewPortWidth,
                Height = TestConfig.Instance.ViewPortHeight
            }
        });

        Page = await _context.NewPageAsync();

        await OnSetUpAsync();
    }

    [TestCleanup]
    public async Task TearDownAsync()
    {
        await OnTearDownAsync();

        if (TestContext.CurrentTestOutcome != UnitTestOutcome.Passed)
        {
            try
            {
                var urls = GetProbeUrls();
                var results = await ProbeEndpointsAsync(urls);

                TestContext.WriteLine("=== Network probe after failure ===");
                foreach (var r in results)
                {
                    TestContext.WriteLine(
                        $"{r.Url} | Success={r.Success} Failure={r.Failure} " +
                        $"Avg={r.AvgMs:0}ms Min={r.MinMs:0}ms Max={r.MaxMs:0}ms " +
                        $"LastStatus={r.LastStatusCode?.ToString() ?? "n/a"} LastError={r.LastError ?? "n/a"}");
                }
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"Network probe failed: {ex.Message}");
            }
        }

        await Page.CloseAsync();

        if (_context != null)
            await _context.CloseAsync();

        if (_browser != null)
            await _browser.CloseAsync();

        _playwright?.Dispose();
    }

     private static IReadOnlyList<string> GetProbeUrls()
    {
        // Optional override:
        // $env:NETWORK_PROBE_URLS="https://www.msftconnecttest.com/connecttest.txt;https://your-app-url/health"
        var fromEnv = Environment.GetEnvironmentVariable("NETWORK_PROBE_URLS");
        if (!string.IsNullOrWhiteSpace(fromEnv))
            return fromEnv.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return new[]
        {
            "https://www.msftconnecttest.com/connecttest.txt",
            "https://uat2.multreescompass.com/Portal/Index#/ONBOARDING"
        };
    }

    private sealed record EndpointProbeResult(
        string Url, int Success, int Failure, double AvgMs, double MinMs, double MaxMs, int? LastStatusCode, string? LastError);

    private static async Task<List<EndpointProbeResult>> ProbeEndpointsAsync(IReadOnlyList<string> urls)
    {
        var output = new List<EndpointProbeResult>();
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };

        foreach (var url in urls)
        {
            var latencies = new List<long>();
            var failure = 0;
            int? lastStatusCode = null;
            string? lastError = null;

            for (var i = 0; i < 5; i++)
            {
                var sw = Stopwatch.StartNew();
                try
                {
                    using var headReq = new HttpRequestMessage(HttpMethod.Head, url);
                    using var headRes = await http.SendAsync(headReq);
                    lastStatusCode = (int)headRes.StatusCode;

                    if (headRes.StatusCode is HttpStatusCode.MethodNotAllowed or HttpStatusCode.NotImplemented)
                    {
                        using var getReq = new HttpRequestMessage(HttpMethod.Get, url);
                        using var getRes = await http.SendAsync(getReq);
                        lastStatusCode = (int)getRes.StatusCode;

                        if (!getRes.IsSuccessStatusCode) failure++;
                        else latencies.Add(sw.ElapsedMilliseconds);
                    }
                    else if (!headRes.IsSuccessStatusCode)
                    {
                        failure++;
                    }
                    else
                    {
                        latencies.Add(sw.ElapsedMilliseconds);
                    }
                }
                catch (Exception ex)
                {
                    failure++;
                    lastError = ex.Message;
                }
                finally
                {
                    sw.Stop();
                }

                await Task.Delay(300);
            }

            var success = latencies.Count;
            output.Add(new EndpointProbeResult(
                url,
                success,
                failure,
                success > 0 ? latencies.Average() : 0,
                success > 0 ? latencies.Min() : 0,
                success > 0 ? latencies.Max() : 0,
                lastStatusCode,
                lastError
            ));
        }

        return output;
    }

    /// <summary>Override to add test-class-specific setup after the page is ready.</summary>
    protected virtual Task OnSetUpAsync() => Task.CompletedTask;

    /// <summary>Override to add test-class-specific teardown before the page closes.</summary>
    protected virtual Task OnTearDownAsync() => Task.CompletedTask;
}
