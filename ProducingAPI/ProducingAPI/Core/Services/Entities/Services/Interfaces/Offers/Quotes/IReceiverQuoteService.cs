using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Quote.ReceiverQuote;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Offers.Quotes
{
    public interface IReceiverQuoteService
    {
        Task<List<GetReceiverQuoteDto>> GetAllReceiverQuotesAsync();
        Task<GetReceiverQuoteDto> GetReceiverQuoteByIdAsync(int receiverQuoteId);
        Task UpdateReceiverQuoteAsync(int receiverQuoteId, UpdateReceiverQuoteDto receiverQuoteDto);
        Task<int> CreateReceiverQuoteAsync(CreateReceiverQuoteDto receiverQuoteDto);
        Task DeleteReceiverQuoteAsync(int receiverQuoteId);
    }
}
