using FluentAssertions;
using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightApiTests.Fixtures;
using PlaywrightApiTests.Helpers;

namespace PlaywrightApiTests.Tests
{
    /// <summary>
    /// Test suite for security headers, auth enforcement, and response header validation.
    /// In a real project this covers: Bearer token auth, API key validation,
    /// CORS headers, rate limiting headers, and security response headers.
    /// Here validated against JSONPlaceholder's public header behaviour.
    /// </summary>
    [TestFixture]
    [Category("Security")]
    public class AuthAndHeadersTests : ApiTestBase
    {
        [Test]
        [Description("All API responses must return Content-Type: application/json")]
        public async Task AllEndpoints_ReturnJsonContentType()
        {
            var endpoints = new[] { "/posts", "/users", "/comments", "/todos" };

            foreach (var endpoint in endpoints)
            {
                var response = await Client.GetAsync(endpoint);
                await ResponseAssertions.AssertContentTypeJsonAsync(response);
            }
        }

        [Test]
        [Description("Response headers must not expose server version information")]
        public async Task ResponseHeaders_DoNotExposeServerVersion()
        {
            var response = await Client.GetAsync("/posts");
            var headers  = response.Headers;

            // Server header should not contain version details (security best practice)
            if (headers.TryGetValue("server", out var serverHeader))
            {
                serverHeader.Should().NotMatchRegex(@"\d+\.\d+",
                    because: "server version info in headers is a security risk");
            }
        }

        [Test]
        [Description("GET /posts with custom Accept header must still return HTTP 200")]
        public async Task GetWithCustomAcceptHeader_ReturnsStatus200()
        {
            var response = await Request.GetAsync("/posts", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    { "Accept", "application/json" },
                    { "X-Requested-With", "PlaywrightTest" }
                }
            });
            await ResponseAssertions.AssertOkAsync(response);
        }

        [Test]
        [Description("POST /posts with JSON Content-Type header must return HTTP 201")]
        public async Task PostWithJsonContentType_ReturnsStatus201()
        {
            var response = await Request.PostAsync("/posts", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    { "Content-Type", "application/json; charset=UTF-8" }
                },
                DataObject = new { title = "Header Test Post", body = "Testing headers", userId = 1 }
            });
            await ResponseAssertions.AssertCreatedAsync(response);
        }

        [Test]
        [Description("Response body must not be empty for any standard GET endpoint")]
        public async Task AllGetEndpoints_ResponseBodyIsNotEmpty()
        {
            var endpoints = new[] { "/posts/1", "/users/1", "/comments/1", "/todos/1" };

            foreach (var endpoint in endpoints)
            {
                var response = await Client.GetAsync(endpoint);
                await ResponseAssertions.AssertBodyNotEmptyAsync(response);
            }
        }

        [Test]
        [Description("All standard endpoints must respond within acceptable time (under 5s)")]
        public async Task AllEndpoints_RespondWithinAcceptableTime()
        {
            var endpoints = new[] { "/posts", "/users", "/comments", "/todos" };

            foreach (var endpoint in endpoints)
            {
                var start    = DateTime.UtcNow;
                var response = await Client.GetAsync(endpoint);
                var elapsed  = (DateTime.UtcNow - start).TotalMilliseconds;

                response.Status.Should().Be(200);
                elapsed.Should().BeLessThan(5000,
                    because: $"{endpoint} must respond within 5 seconds (took {elapsed}ms)");
            }
        }
    }
}
