using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.DTOs.Entities.User.QueryParameters;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Core.Services.Identity;

namespace ProducingAPI.Controllers.Entity
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(ICurvIdentityService curvIdentityService,
        IUserService userService) : ControllerBase
    {
        private readonly ICurvIdentityService _curvIdentityService = curvIdentityService;
        private readonly IUserService _userService = userService;

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserById(string userId)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            return Ok(user);
        }

        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateUserProfile(string userId, [FromBody] UpdateUserDto updateUserDto)
        {
            await _userService.UpdateUserProfileAsync(userId, updateUserDto);
            return NoContent();
        }

        [HttpGet("current")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var token = Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();//User.FindFirst("uid")?.Value;

            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Invalid token" });

            try
            {
                var user = await _curvIdentityService.GetCurrentUserAsync(token);
                return Ok(user);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, new { message = "Error retrieving user data", details = ex.Message });
            }
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("sales-people/paged")]
        public async Task<IActionResult> GetPagedSalesPeople([FromQuery] SalesPeopleQueryParameters parameters)
        {
            var result = await _userService.GetPagedSalesPeopleAsync(parameters);
            return Ok(result);
        }

        [HttpGet("sales-people")]
        public async Task<IActionResult> GetSalesPeople()
        {
            var result = await _userService.GetSalesPeopleAsync();
            return Ok(result);
        }

        [HttpGet("accounting-eligible")]
        public async Task<IActionResult> GetAccountingEligibleUsers()
        {
            var result = await _userService.GetAccountingEligibleUsersAsync();
            return Ok(result);
        }
    }
}
