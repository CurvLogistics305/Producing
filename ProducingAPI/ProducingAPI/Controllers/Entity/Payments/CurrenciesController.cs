using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Currency;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;

namespace ProducingAPI.Controllers.Entity.Payments
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrenciesController(ICurrencyService currencyService) : ControllerBase
    {
        private readonly ICurrencyService _currencyService = currencyService;

        [HttpGet("{currencyId}")]
        public async Task<IActionResult> GetCurrencyById(int currencyId)
        {
            var currency = await _currencyService.GetCurrencyByIdAsync(currencyId);

            if (currency == null)
                return NotFound();

            return Ok(currency);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCurrencies()
        {
            var currencies = await _currencyService.GetAllCurrenciesAsync();
            return Ok(currencies);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCurrency([FromBody] CreateCurrencyDto currencyDto)
        {
            var createdCurrencyId = await _currencyService.CreateCurrencyAsync(currencyDto);
            return CreatedAtAction(nameof(GetCurrencyById), new { currencyId = createdCurrencyId }, currencyDto);
        }

        [HttpPut("{currencyId}")]
        public async Task<IActionResult> UpdateCurrency(int currencyId, [FromBody] UpdateCurrencyDto currencyDto)
        {
            await _currencyService.UpdateCurrencyAsync(currencyId, currencyDto);
            return NoContent();
        }

        [HttpDelete("{currencyId}")]
        public async Task<IActionResult> DeleteCurrency(int currencyId)
        {
            await _currencyService.DeleteCurrencyAsync(currencyId);
            return NoContent();
        }
    }
}
