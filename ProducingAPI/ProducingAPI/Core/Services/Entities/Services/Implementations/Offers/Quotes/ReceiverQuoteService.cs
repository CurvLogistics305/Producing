using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Quote.ReceiverQuote;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Quotes;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Quotes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers.Quotes;

namespace ProducingAPI.Core.Services.Entities.Implementations.Offers.Quotes
{
    public class ReceiverQuoteService(IReceiverQuoteRepository receiverQuoteRepository) : IReceiverQuoteService
    {
        private readonly IReceiverQuoteRepository _receiverQuoteRepository = receiverQuoteRepository;

        public async Task<GetReceiverQuoteDto> GetReceiverQuoteByIdAsync(int receiverQuoteId)
        {
            var receiverQuote = await _receiverQuoteRepository.GetByIdAsync(receiverQuoteId)
                ?? throw new Exception("ReceiverQuote not found");

            return new GetReceiverQuoteDto
            {
                ReceiverQuoteId = receiverQuote.ReceiverQuoteId,
                Amount = receiverQuote.Amount,
                LastUpdatedOn = receiverQuote.LastUpdatedOn,
                CostLineItemIds = receiverQuote.CostLineItems.Select(cli => cli.CostLineItemId).ToList()
            };
        }

        public async Task<List<GetReceiverQuoteDto>> GetAllReceiverQuotesAsync()
        {
            var receiverQuotes = await _receiverQuoteRepository.GetAllAsync();

            return receiverQuotes.Select(rq => new GetReceiverQuoteDto
            {
                ReceiverQuoteId = rq.ReceiverQuoteId,
                Amount = rq.Amount,
                LastUpdatedOn = rq.LastUpdatedOn,
                CostLineItemIds = rq.CostLineItems.Select(cli => cli.CostLineItemId).ToList()
            }).ToList();
        }

        public async Task<int> CreateReceiverQuoteAsync(CreateReceiverQuoteDto receiverQuoteDto)
        {
            var receiverQuote = new ReceiverQuote
            {
                Amount = receiverQuoteDto.Amount,
                LastUpdatedOn = receiverQuoteDto.LastUpdatedOn
            };

            await _receiverQuoteRepository.AddAsync(receiverQuote);

            return receiverQuote.ReceiverQuoteId;
        }

        public async Task UpdateReceiverQuoteAsync(int receiverQuoteId, UpdateReceiverQuoteDto receiverQuoteDto)
        {
            var receiverQuote = await _receiverQuoteRepository.GetByIdAsync(receiverQuoteId)
                ?? throw new Exception("ReceiverQuote not found");

            receiverQuote.Amount = receiverQuoteDto.Amount;
            receiverQuote.LastUpdatedOn = receiverQuoteDto.LastUpdatedOn;

            await _receiverQuoteRepository.UpdateAsync(receiverQuote);
        }

        public async Task DeleteReceiverQuoteAsync(int receiverQuoteId)
        {
            _ = await _receiverQuoteRepository.GetByIdAsync(receiverQuoteId)
                ?? throw new Exception("ReceiverQuote not found");

            await _receiverQuoteRepository.DeleteAsync(receiverQuoteId);
        }
    }
}
