using Microsoft.Playwright;
using Newtonsoft.Json;

namespace PlaywrightApiTests.Helpers
{
    /// <summary>
    /// Wraps Playwright APIRequestContext with typed helpers and
    /// consistent response/assertion utilities used across all test suites.
    /// </summary>
    public class ApiClient
    {
        private readonly IAPIRequestContext _request;

        public ApiClient(IAPIRequestContext request)
        {
            _request = request;
        }

        // ── GET ──────────────────────────────────────────────────────────────

        public async Task<IAPIResponse> GetAsync(string endpoint)
            => await _request.GetAsync(endpoint);

        public async Task<T?> GetAsync<T>(string endpoint)
        {
            var response = await _request.GetAsync(endpoint);
            var json = await response.TextAsync();
            return JsonConvert.DeserializeObject<T>(json);
        }

        // ── POST ─────────────────────────────────────────────────────────────

        public async Task<IAPIResponse> PostAsync(string endpoint, object payload)
        {
            return await _request.PostAsync(endpoint, new APIRequestContextOptions
            {
                DataObject = payload
            });
        }

        public async Task<T?> PostAsync<T>(string endpoint, object payload)
        {
            var response = await PostAsync(endpoint, payload);
            var json = await response.TextAsync();
            return JsonConvert.DeserializeObject<T>(json);
        }

        // ── PUT ──────────────────────────────────────────────────────────────

        public async Task<IAPIResponse> PutAsync(string endpoint, object payload)
        {
            return await _request.PutAsync(endpoint, new APIRequestContextOptions
            {
                DataObject = payload
            });
        }

        // ── PATCH ────────────────────────────────────────────────────────────

        public async Task<IAPIResponse> PatchAsync(string endpoint, object payload)
        {
            return await _request.PatchAsync(endpoint, new APIRequestContextOptions
            {
                DataObject = payload
            });
        }

        // ── DELETE ───────────────────────────────────────────────────────────

        public async Task<IAPIResponse> DeleteAsync(string endpoint)
            => await _request.DeleteAsync(endpoint);

        // ── HELPERS ──────────────────────────────────────────────────────────

        public async Task<T?> DeserializeAsync<T>(IAPIResponse response)
        {
            var json = await response.TextAsync();
            return JsonConvert.DeserializeObject<T>(json);
        }

        public async Task<string> GetBodyAsync(IAPIResponse response)
            => await response.TextAsync();
    }
}
