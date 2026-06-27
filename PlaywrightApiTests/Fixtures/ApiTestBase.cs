using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightApiTests.Helpers;

namespace PlaywrightApiTests.Fixtures
{
    /// <summary>
    /// Base fixture initialising Playwright APIRequestContext.
    /// All test classes inherit from this to share a single request context
    /// per test run, keeping setup/teardown DRY across 40+ test cases.
    /// </summary>
    [TestFixture]
    public abstract class ApiTestBase
    {
        protected IPlaywright Playwright { get; private set; } = null!;
        protected IAPIRequestContext Request { get; private set; } = null!;
        protected ApiClient Client { get; private set; } = null!;

        protected virtual string BaseUrl => "https://jsonplaceholder.typicode.com";

        [OneTimeSetUp]
        public async Task InitialisePlaywright()
        {
            Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            Request = await Playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = BaseUrl,
                ExtraHTTPHeaders = new Dictionary<string, string>
                {
                    { "Accept",       "application/json" },
                    { "Content-Type", "application/json" }
                }
            });
            Client = new ApiClient(Request);
        }

        [OneTimeTearDown]
        public async Task DisposePlaywright()
        {
            await Request.DisposeAsync();
            Playwright.Dispose();
        }
    }
}
