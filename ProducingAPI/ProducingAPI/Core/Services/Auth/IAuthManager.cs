using CSharpFunctionalExtensions;
using ProducingAPI.Core.Domain.DTOs.Requests.Tokens;
using ProducingAPI.Core.Domain.DTOs.Requests.Users;
using ProducingAPI.Core.Domain.DTOs.Responses;

namespace ProducingAPI.Core.Services.Auth
{
    public interface IAuthManager
    {
        Task<AuthResult> LoginAsync(UserLoginRequest request);
        Task<AuthResult> RefreshTokenAsync(RefreshTokenRequest request);
        Task<Result> LogoutAsync(string userId);
        Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request);
        Task<Result> ResetPasswordAsync(ResetPasswordRequest request);
    }
}
