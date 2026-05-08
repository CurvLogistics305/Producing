using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Quote;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Offers.Quotes
{
    public interface IQuoteService
    {
        Task<List<GetQuoteDto>> GetAllQuotesAsync();
        Task<GetQuoteDto> GetQuoteByIdAsync(int quoteId);
        Task<int> CreateQuoteAsync(CreateQuoteDto quoteDto);
        Task UpdateQuoteAsync(int quoteId, UpdateQuoteDto quoteDto);
        Task DeleteQuoteAsync(int quoteId);
    }
}
