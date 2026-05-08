namespace ProducingAPI.Core.Domain.Models
{
    public class Jwt
    {
        public string Secret { get; init; }
        public string Issuer { get; init; }
        public string Audience { get; init; }
        public int ExpiryInMinutes { get; init; }
        public int RefreshTokenExpiryInDays { get; init; }
    }
}
