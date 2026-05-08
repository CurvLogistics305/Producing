using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Quote.ReceiverQuote;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Quotes;

namespace ProducingAPI.Controllers.Entity.Offers.Quotes
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReceiverQuotesController : ControllerBase
    {
        private readonly IReceiverQuoteService _receiverQuoteService;

        public ReceiverQuotesController(IReceiverQuoteService receiverQuoteService)
        {
            _receiverQuoteService = receiverQuoteService;
        }

        [HttpGet("{receiverQuoteId}")]
        public async Task<IActionResult> GetReceiverQuoteById(int receiverQuoteId)
        {
            var receiverQuote = await _receiverQuoteService.GetReceiverQuoteByIdAsync(receiverQuoteId);

            if (receiverQuote == null)
                return NotFound();

            return Ok(receiverQuote);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReceiverQuotes()
        {
            var receiverQuotes = await _receiverQuoteService.GetAllReceiverQuotesAsync();
            return Ok(receiverQuotes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReceiverQuote([FromBody] CreateReceiverQuoteDto receiverQuoteDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdReceiverQuoteId = await _receiverQuoteService.CreateReceiverQuoteAsync(receiverQuoteDto);
            return CreatedAtAction(nameof(GetReceiverQuoteById), new { createdReceiverQuoteId }, receiverQuoteDto);
        }

        [HttpPut("{receiverQuoteId}")]
        public async Task<IActionResult> UpdateReceiverQuote(int receiverQuoteId, [FromBody] UpdateReceiverQuoteDto receiverQuoteDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _receiverQuoteService.UpdateReceiverQuoteAsync(receiverQuoteId, receiverQuoteDto);
            return NoContent();
        }

        [HttpDelete("{receiverQuoteId}")]
        public async Task<IActionResult> DeleteReceiverQuote(int receiverQuoteId)
        {
            await _receiverQuoteService.DeleteReceiverQuoteAsync(receiverQuoteId);
            return NoContent();
        }
    }
}
