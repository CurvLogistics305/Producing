using CSharpFunctionalExtensions;
using Newtonsoft.Json;
using ProducingAPI.Core.Domain.DTOs.Requests.Tokens;
using ProducingAPI.Core.Domain.DTOs.Requests.Users;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.DTOs.Users;
using ProducingAPI.Core.Domain.Entities.Global;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Extensions.Entity;
using System.Net.Http.Headers;
using System.Text;

namespace ProducingAPI.Core.Services.Identity
{
    public class CurvIdentityService(ApplicationDbContext context,
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<CurvIdentityService> logger) : ICurvIdentityService
    {
        private readonly HttpClient _httpClient = httpClient;
        private readonly string _baseUrl = configuration["CurvIdentityApi:BaseUrl"];
        private readonly ILogger<CurvIdentityService> _logger = logger;

        //NOTE: Perhaps can swap to user repository later
        private readonly ApplicationDbContext _context = context;

        public async Task<List<UserDto>> GetAllUsersAsync(string token)
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/api/Users/GetAll");
            requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            try
            {
                var response = await _httpClient.SendAsync(requestMessage);
                response.EnsureSuccessStatusCode();

                var users = await response.Content.ReadFromJsonAsync<List<UserDto>>();

                return users;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting current user from CurvIdentity.");
                throw;
            }
        }

        public async Task<UserDto> GetCurrentUserAsync(string token)
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/api/Users/current");
            requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            try
            {
                var response = await _httpClient.SendAsync(requestMessage);
                response.EnsureSuccessStatusCode();

                var user = await response.Content.ReadFromJsonAsync<UserDto>();
                await SyncUser(user);

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting current user from CurvIdentity.");
                throw;
            }
        }

        private async Task SyncUser(UserDto userDto)
        {
            if (userDto == null)
                throw new ArgumentNullException(nameof(userDto), "UserDto is null");

            if (string.IsNullOrEmpty(userDto.UserId))
                throw new ArgumentException("UserDto.UserId is null or empty", nameof(userDto.UserId));

            var user = await _context.Users.FindAsync(userDto.UserId);
            if (user == null)
            {
                user = new User
                {
                    UserId = userDto.UserId,
                    FirstName = userDto.FirstName,
                    LastName = userDto.LastName,
                    CreatedById = userDto.CreatedById,
                    CreatedDate = userDto.CreatedDate,
                    UpdatedById = userDto.UpdatedById,
                    LastUpdatedOn = userDto.LastUpdatedOn,
                    Email = userDto.Email,
                    AvatarUrl = userDto.AvatarUrl,
                    Roles = userDto.Roles ?? [],
                    IsActive = userDto.IsActive,
                    DeactivatedOn = userDto.DeactivatedOn
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return;
            }

            if (user.HasChanged(userDto))
                await _context.SaveChangesAsync(); // Only save if changes were made
        }

        public async Task<AuthResult> LoginAsync(UserLoginRequest request)
        {
            _logger.LogInformation("Sending login request to CurvIdentityAPI");

            HttpResponseMessage response = null;
            try
            {
                response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/api/Auth/Login", request);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation($"Response content: {responseContent}");

                var authResult = JsonConvert.DeserializeObject<AuthResult>(responseContent);
                _logger.LogInformation($"Login result: Success={authResult?.Success}, Errors={string.Join(", ", authResult?.Errors ?? new List<string>())}, AccessToken={authResult?.Token}, RefreshToken={authResult?.RefreshToken}");
                return authResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while logging in");

                if (response != null)
                    _logger.LogError($"Response: {await response.Content.ReadAsStringAsync()}");

                return new AuthResult { Success = false, Errors = new List<string> { ex.Message } };
            }
        }

        public async Task<Result> LogoutAsync(string userId)
        {
            _logger.LogInformation("Sending logout request to CurvIdentityAPI");

            HttpResponseMessage response = null;
            try
            {
                var requestContent = new StringContent(JsonConvert.SerializeObject(new { userId }), Encoding.UTF8, "application/json");
                response = await _httpClient.PostAsync($"{_baseUrl}/api/Auth/Logout", requestContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation($"Response content: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Logout successful");
                    return Result.Success();
                }
                else
                {
                    _logger.LogWarning("Logout failed with status code: {StatusCode}", response.StatusCode);
                    return Result.Failure("Logout failed");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while logging out");

                if (response != null)
                    _logger.LogError($"Response: {await response.Content.ReadAsStringAsync()}");

                return Result.Failure(ex.Message);
            }
        }

        public async Task<AuthResult> RefreshTokenAsync(RefreshTokenRequest request)
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/api/Auth/refresh-token")
            {
                Content = JsonContent.Create(request)
            };

            requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", request.Token);
            _logger.LogInformation($"Sending refresh token request with Authorization header: {requestMessage.Headers.Authorization}");

            HttpResponseMessage response = null;
            try
            {
                response = await _httpClient.SendAsync(requestMessage);
                response.EnsureSuccessStatusCode();

                var authResult = await response.Content.ReadFromJsonAsync<AuthResult>();
                _logger.LogInformation($"Refresh token result: Success={authResult.Success}, Errors={string.Join(", ", authResult.Errors ?? new List<string>())}, AccessToken={authResult.Token}, RefreshToken={authResult.RefreshToken}");
                return authResult;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Error during refresh token request");
                return new AuthResult { Success = false, Errors = new List<string> { ex.Message } };
            }
            finally
            {
                _logger.LogInformation($"Received response: {(response != null ? response.StatusCode.ToString() : "No response")}");
            }
        }

        public async Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            try
            {
                var requestContent = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_baseUrl}/api/Auth/forgot-password", requestContent);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Failed to send forgot password request: {error}");
                    return Result.Failure("Failed to send forgot password request.");
                }

                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while sending forgot password request.");
                return Result.Failure("An error occurred while processing the forgot password request.");
            }
        }

        public async Task<Result> ResetPasswordAsync(ResetPasswordRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/api/Auth/reset-password", request);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Failed to reset password: {errorContent}");
                    return Result.Failure("Failed to reset password.");
                }

                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while resetting password.");
                return Result.Failure("An error occurred while processing the password reset.");
            }
        }
    }
}

//public async Task<UserDto> GetCurrentUserAsync(string token)
//{
//    var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/api/Users/current");
//    requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

//    _logger.LogInformation("Sending request to CurvIdentity to get current user. Request: {Request}", requestMessage);

//    try
//    {
//        var response = await _httpClient.SendAsync(requestMessage);
//        _logger.LogInformation($"Received response: {response.StatusCode}");

//        if (!response.IsSuccessStatusCode)
//        {
//            var errorContent = await response.Content.ReadAsStringAsync();
//            _logger.LogError("Error response from CurvIdentity API: {StatusCode}, {Content}", response.StatusCode, errorContent);
//            throw new HttpRequestException($"CurvIdentity API responded with status code {response.StatusCode}: {errorContent}");
//        }

//        var user = await response.Content.ReadFromJsonAsync<UserDto>();
//        _logger.LogInformation("Successfully retrieved user from CurvIdentity.");
//        return user;
//    }
//    catch (Exception ex)
//    {
//        _logger.LogError(ex, "Error getting current user from CurvIdentity.");
//        throw;
//    }
//}