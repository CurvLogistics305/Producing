namespace ProducingAPI.Core.Domain.DTOs.Requests.Tokens
{
    public class RefreshTokenRequest
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }
}
