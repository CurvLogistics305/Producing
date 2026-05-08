using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Requests.Tokens;
using ProducingAPI.Core.Domain.DTOs.Requests.Users;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Services.Auth;
using System.Security.Claims;

namespace ProducingAPI.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthManager authManager) : ControllerBase
    {
        private readonly IAuthManager _authManager = authManager;

        [Authorize]
        [HttpGet("session/ping")]
        public IActionResult Ping()
        {
            return Ok(new { status = "ok" });
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] UserLoginRequest model)
        {
            var result = await _authManager.LoginAsync(model);

            if (!result.Success)
                return Unauthorized(result.Errors);
            return Ok(new AuthResult
            {
                Success = result.Success,
                Token = result.Token,
                RefreshToken = result.RefreshToken,
                Errors = result.Errors
            });
        }

        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirst("uid")?.Value;
            if (userId == null)
                return Unauthorized(new { message = "Invalid user" });

            var result = await _authManager.LogoutAsync(userId);

            if (result.IsFailure)
                return BadRequest(new { message = result.Error });

            HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity());

            return Ok(new { message = "Logged out successfully" });
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest model)
        {
            var result = await _authManager.RefreshTokenAsync(model);

            if (!result.Success)
                return BadRequest(result.Errors);

            return Ok(new AuthResult
            {
                Success = result.Success,
                Token = result.Token,
                RefreshToken = result.RefreshToken,
                Errors = result.Errors
            });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] Core.Domain.DTOs.Requests.Users.ForgotPasswordRequest request)
        {
            try
            {
                var result = await _authManager.ForgotPasswordAsync(request);

                if (!result.IsSuccess)
                    return BadRequest(new { error = result.Error });

                return Ok(new { message = "Password reset link has been sent to your email." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while processing your request.", details = ex.Message });
            }
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] Core.Domain.DTOs.Requests.Users.ResetPasswordRequest request)
        {
            var result = await _authManager.ResetPasswordAsync(request);

            if (!result.IsSuccess)
                return BadRequest(new { error = result.Error });

            return Ok(new { message = "Password reset successful." });
        }
    }
}
