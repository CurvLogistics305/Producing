using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Quote;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Quotes;

namespace ProducingAPI.Controllers.Entity.Offers.Quotes
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuotesController : ControllerBase
    {
        private readonly IQuoteService _quoteService;

        public QuotesController(IQuoteService quoteService)
        {
            _quoteService = quoteService;
        }

        [HttpGet("{quoteId}")]
        public async Task<IActionResult> GetQuoteById(int quoteId)
        {
            var quote = await _quoteService.GetQuoteByIdAsync(quoteId);

            if (quote == null)
                return NotFound();

            return Ok(quote);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllQuotes()
        {
            var quotes = await _quoteService.GetAllQuotesAsync();
            return Ok(quotes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuote([FromBody] CreateQuoteDto quoteDto)
        {
            var createdQuoteId = await _quoteService.CreateQuoteAsync(quoteDto);
            return CreatedAtAction(nameof(GetQuoteById), new { quoteId = createdQuoteId }, quoteDto);
        }

        [HttpPut("{quoteId}")]
        public async Task<IActionResult> UpdateQuote(int quoteId, [FromBody] UpdateQuoteDto quoteDto)
        {
            await _quoteService.UpdateQuoteAsync(quoteId, quoteDto);
            return NoContent();
        }

        [HttpDelete("{quoteId}")]
        public async Task<IActionResult> DeleteQuote(int quoteId)
        {
            await _quoteService.DeleteQuoteAsync(quoteId);
            return NoContent();
        }
    }
}
