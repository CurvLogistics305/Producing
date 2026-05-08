using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounts.AccountDetail;
using ProducingAPI.Core.Services.Entities.Interfaces.Accounts;

namespace ProducingAPI.Controllers.Entity.Accounts
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountDetailsController : ControllerBase
    {
        private readonly IAccountDetailService _accountDetailService;

        public AccountDetailsController(IAccountDetailService accountDetailService)
        {
            _accountDetailService = accountDetailService;
        }

        [HttpGet("{accountDetailId}")]
        public async Task<IActionResult> GetAccountDetailById(int accountDetailId)
        {
            var accountDetail = await _accountDetailService.GetAccountDetailByIdAsync(accountDetailId);
            return Ok(accountDetail);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAccountDetails()
        {
            var accountDetails = await _accountDetailService.GetAllAccountDetailsAsync();
            return Ok(accountDetails);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccountDetail([FromBody] CreateAccountDetailDto accountDetailDto)
        {
            var createdAccountDetailId = await _accountDetailService.CreateAccountDetailAsync(accountDetailDto);
            return CreatedAtAction(nameof(GetAccountDetailById), new { accountDetailId = createdAccountDetailId }, accountDetailDto);
        }

        [HttpPut("{accountDetailId}")]
        public async Task<IActionResult> UpdateAccountDetail(int accountDetailId, [FromBody] UpdateAccountDetailDto accountDetailDto)
        {
            await _accountDetailService.UpdateAccountDetailAsync(accountDetailId, accountDetailDto);
            return NoContent();
        }

        [HttpDelete("{accountDetailId}")]
        public async Task<IActionResult> DeleteAccountDetail(int accountDetailId)
        {
            await _accountDetailService.DeleteAccountDetailAsync(accountDetailId);
            return NoContent();
        }
    }
}