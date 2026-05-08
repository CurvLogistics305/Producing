using Intuit.Ipp.OAuth2PlatformClient;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using ProducingAPI.Configuration;
using System.Net.Http.Headers;

namespace ProducingAPI.Core.Services.QuickBooks
{
    public class QuickBooksService : IQuickBooksService
    {
        private readonly QuickBooksConfig _config;
        private readonly HttpClient _httpClient;

        public QuickBooksService(IOptions<QuickBooksConfig> config, IHttpClientFactory httpClientFactory)
        {
            _config = config.Value;
            _httpClient = httpClientFactory.CreateClient("QuickBooksClient");
        }

        public string GetAuthorizationUrl(string csrfToken)
        {
            var client = new OAuth2Client(_config.ClientId, _config.ClientSecret, _config.RedirectUrl, _config.Environment == "sandbox" ? "sandbox" : "production");
            var scopes = new List<string> { "com.intuit.quickbooks.accounting" };
            return client.GetAuthorizationURL(scopes, csrfToken);
        }

        public async Task<(string accessToken, string refreshToken)> GetTokensAsync(string code)
        {
            var client = new OAuth2Client(_config.ClientId, _config.ClientSecret, _config.RedirectUrl, _config.Environment == "sandbox" ? "sandbox" : "production");
            var tokenResponse = await client.GetBearerTokenAsync(code);

            return (tokenResponse.AccessToken, tokenResponse.RefreshToken);
        }

        public async Task<T> GetQuickBooksDataAsync<T>(string realmId, string accessToken, string endpoint)
        {
            var baseUrl = _config.Environment == "sandbox"
                            ? "https://sandbox-quickbooks.api.intuit.com"
                            : "https://quickbooks.api.intuit.com";

            var requestUrl = $"{baseUrl}/v3/company/{realmId}/{endpoint}";

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            var response = await _httpClient.GetAsync(requestUrl);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(content);
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Error fetching QuickBooks data: {errorContent}");
            }
        }

        public async Task<string> RefreshTokenAsync(string refreshToken)
        {
            var client = new OAuth2Client(_config.ClientId, _config.ClientSecret, _config.RedirectUrl, _config.Environment == "sandbox" ? "sandbox" : "production");
            var tokenResponse = await client.RefreshTokenAsync(refreshToken);

            return tokenResponse.AccessToken;
        }

        public async Task<bool> ValidateTokenAsync(string accessToken)
        {
            var baseUrl = _config.Environment == "sandbox"
                            ? "https://sandbox-quickbooks.api.intuit.com"
                            : "https://quickbooks.api.intuit.com";

            var requestUrl = $"{baseUrl}/v3/companyinfo";

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            var response = await _httpClient.GetAsync(requestUrl);

            return response.IsSuccessStatusCode;
        }
    }
}
