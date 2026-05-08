using CSharpFunctionalExtensions;
using ProducingAPI.Core.Domain.DTOs.Requests.Tokens;
using ProducingAPI.Core.Domain.DTOs.Requests.Users;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.DTOs.Users;

namespace ProducingAPI.Core.Services.Identity
{
    public interface ICurvIdentityService
    {
        Task<List<UserDto>> GetAllUsersAsync(string token);
        Task<UserDto> GetCurrentUserAsync(string token);
        Task<AuthResult> LoginAsync(UserLoginRequest request);
        Task<AuthResult> RefreshTokenAsync(RefreshTokenRequest request);
        Task<Result> LogoutAsync(string userId);
        Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request);
        Task<Result> ResetPasswordAsync(ResetPasswordRequest request);
    }
}
