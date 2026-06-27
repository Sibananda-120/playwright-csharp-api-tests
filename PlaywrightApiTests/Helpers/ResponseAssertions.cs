using FluentAssertions;
using Microsoft.Playwright;
using Newtonsoft.Json.Linq;

namespace PlaywrightApiTests.Helpers
{
    /// <summary>
    /// Custom assertion helpers for API response validation.
    /// Centralises common checks so individual tests stay focused on behaviour.
    /// </summary>
    public static class ResponseAssertions
    {
        public static async Task AssertStatusCodeAsync(IAPIResponse response, int expected)
        {
            response.Status.Should().Be(expected,
                because: $"expected HTTP {expected} but got {response.Status} for {response.Url}");
        }

        public static async Task AssertOkAsync(IAPIResponse response)
            => await AssertStatusCodeAsync(response, 200);

        public static async Task AssertCreatedAsync(IAPIResponse response)
            => await AssertStatusCodeAsync(response, 201);

        public static async Task AssertNotFoundAsync(IAPIResponse response)
            => await AssertStatusCodeAsync(response, 404);

        public static async Task AssertContentTypeJsonAsync(IAPIResponse response)
        {
            var contentType = response.Headers.GetValueOrDefault("content-type") ?? "";
            contentType.Should().Contain("application/json",
                because: "API responses must return JSON content-type");
        }

        public static async Task AssertBodyNotEmptyAsync(IAPIResponse response)
        {
            var body = await response.TextAsync();
            body.Should().NotBeNullOrWhiteSpace(because: "response body should not be empty");
        }

        public static async Task AssertJsonFieldExistsAsync(IAPIResponse response, string fieldName)
        {
            var body = await response.TextAsync();
            var json = JToken.Parse(body);
            json[fieldName].Should().NotBeNull(because: $"field '{fieldName}' must exist in response");
        }

        public static async Task AssertArrayNotEmptyAsync(IAPIResponse response)
        {
            var body = await response.TextAsync();
            var array = JArray.Parse(body);
            array.Should().NotBeEmpty(because: "response array should contain at least one item");
        }

        public static async Task AssertArrayCountAsync(IAPIResponse response, int expectedCount)
        {
            var body = await response.TextAsync();
            var array = JArray.Parse(body);
            array.Count.Should().Be(expectedCount,
                because: $"expected {expectedCount} items in response array");
        }
    }
}
