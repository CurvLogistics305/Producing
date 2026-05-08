namespace ProducingAPI.Core.Domain.DTOs.Requests.Users
{
    public class ForgotPasswordRequest
    {
        public string Email { get; set; }
        public string ClientBaseUrl { get; set; }
    }
}
