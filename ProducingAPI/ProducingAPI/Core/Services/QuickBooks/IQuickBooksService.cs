namespace ProducingAPI.Core.Services.QuickBooks
{
    public interface IQuickBooksService
    {
        string GetAuthorizationUrl(string csrfToken);
        Task<(string accessToken, string refreshToken)> GetTokensAsync(string code);
        Task<T> GetQuickBooksDataAsync<T>(string realmId, string accessToken, string endpoint);
        Task<string> RefreshTokenAsync(string refreshToken);
        Task<bool> ValidateTokenAsync(string accessToken);
    }
}
