using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.AllowedCurrency;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;

namespace ProducingAPI.Controllers.Entity.Payments
{
    [Route("api/[controller]")]
    [ApiController]
    public class AllowedCurrenciesController : ControllerBase
    {
        private readonly IAllowedCurrencyService _allowedCurrencyService;

        public AllowedCurrenciesController(IAllowedCurrencyService allowedCurrencyService)
        {
            _allowedCurrencyService = allowedCurrencyService;
        }

        [HttpGet("{allowedCurrencyId}")]
        public async Task<IActionResult> GetAllowedCurrencyById(int allowedCurrencyId)
        {
            var allowedCurrency = await _allowedCurrencyService.GetAllowedCurrencyByIdAsync(allowedCurrencyId);

            if (allowedCurrency == null)
                return NotFound();

            return Ok(allowedCurrency);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAllowedCurrencies()
        {
            var allowedCurrencies = await _allowedCurrencyService.GetAllAllowedCurrenciesAsync();
            return Ok(allowedCurrencies);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAllowedCurrency([FromBody] CreateAllowedCurrencyDto allowedCurrencyDto)
        {
            var createdAllowedCurrencyId = await _allowedCurrencyService.CreateAllowedCurrencyAsync(allowedCurrencyDto);
            return CreatedAtAction(nameof(GetAllowedCurrencyById), new { allowedCurrencyId = createdAllowedCurrencyId }, allowedCurrencyDto);
        }

        [HttpPut("{allowedCurrencyId}")]
        public async Task<IActionResult> UpdateAllowedCurrency(int allowedCurrencyId, [FromBody] UpdateAllowedCurrencyDto allowedCurrencyDto)
        {
            await _allowedCurrencyService.UpdateAllowedCurrencyAsync(allowedCurrencyId, allowedCurrencyDto);
            return NoContent();
        }

        [HttpDelete("{allowedCurrencyId}")]
        public async Task<IActionResult> DeleteAllowedCurrency(int allowedCurrencyId)
        {
            await _allowedCurrencyService.DeleteAllowedCurrencyAsync(allowedCurrencyId);
            return NoContent();
        }
    }
}
