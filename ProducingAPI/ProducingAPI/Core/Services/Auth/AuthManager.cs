using CSharpFunctionalExtensions;
using ProducingAPI.Core.Domain.DTOs.Requests.Tokens;
using ProducingAPI.Core.Domain.DTOs.Requests.Users;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Services.Identity;

namespace ProducingAPI.Core.Services.Auth
{
    public class AuthManager(ICurvIdentityService curvIdentityService) : IAuthManager
    {
        private readonly ICurvIdentityService _curvIdentityService = curvIdentityService;

        public Task<AuthResult> LoginAsync(UserLoginRequest request)
        {
            return _curvIdentityService.LoginAsync(request);
        }

        public Task<AuthResult> RefreshTokenAsync(RefreshTokenRequest request)
        {
            return _curvIdentityService.RefreshTokenAsync(request);
        }

        public Task<Result> LogoutAsync(string userId)
        {
            return _curvIdentityService.LogoutAsync(userId);
        }

        public async Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            return await _curvIdentityService.ForgotPasswordAsync(request);
        }

        public async Task<Result> ResetPasswordAsync(ResetPasswordRequest request)
        {
            return await _curvIdentityService.ResetPasswordAsync(request);
        }
    }
}
