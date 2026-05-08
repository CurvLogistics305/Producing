using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Quote;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Quotes;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Quotes;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers.Quotes;

namespace ProducingAPI.Core.Services.Entities.Implementations.Offers.Quotes
{
    public class QuoteService(
            IQuoteRepository quoteRepository,
            IUserService userService,
            IOwnerRequestService ownerRequestService,
            IReceiverQuoteService receiverQuoteService) : IQuoteService
    {
        private readonly IQuoteRepository _quoteRepository = quoteRepository;
        private readonly IUserService _userService = userService;
        private readonly IOwnerRequestService _ownerRequestService = ownerRequestService;
        private readonly IReceiverQuoteService _receiverQuoteService = receiverQuoteService;

        public async Task<GetQuoteDto> GetQuoteByIdAsync(int quoteId)
        {
            var quote = await _quoteRepository.GetByIdAsync(quoteId)
                       ?? throw new Exception("Quote not found");

            return new GetQuoteDto
            {
                QuoteId = quote.QuoteId,
                CreatedBy = quote.CreatedBy,
                OwnerRequestId = quote.OwnerRequestId,
                ReceiverQuoteId = quote.ReceiverQuoteId
            };
        }

        public async Task<List<GetQuoteDto>> GetAllQuotesAsync()
        {
            var quotes = await _quoteRepository.GetAllAsync();

            var result = new List<GetQuoteDto>();
            foreach (var quote in quotes)
            {
                result.Add(new GetQuoteDto
                {
                    QuoteId = quote.QuoteId,
                    CreatedBy = quote.CreatedBy,
                    OwnerRequestId = quote.OwnerRequestId,
                    ReceiverQuoteId = quote.ReceiverQuoteId
                });
            }
            return result;
        }

        public async Task<int> CreateQuoteAsync(CreateQuoteDto quoteDto)
        {
            _ = await _userService.GetUserByIdAsync(quoteDto.CreatedBy)
                ?? throw new Exception("User not found");

            _ = await _ownerRequestService.GetOwnerRequestByIdAsync(quoteDto.OwnerRequestId)
                ?? throw new Exception("OwnerRequest not found");

            _ = await _receiverQuoteService.GetReceiverQuoteByIdAsync(quoteDto.ReceiverQuoteId)
                ?? throw new Exception("ReceiverQuote not found");

            var quote = new Quote
            {
                CreatedBy = quoteDto.CreatedBy,
                OwnerRequestId = quoteDto.OwnerRequestId,
                ReceiverQuoteId = quoteDto.ReceiverQuoteId
            };

            await _quoteRepository.AddAsync(quote);

            return quote.QuoteId;
        }

        public async Task UpdateQuoteAsync(int quoteId, UpdateQuoteDto quoteDto)
        {
            var quote = await _quoteRepository.GetByIdAsync(quoteId)
                       ?? throw new Exception("Quote not found");

            _ = await _userService.GetUserByIdAsync(quoteDto.CreatedBy)
                ?? throw new Exception("User not found");

            _ = await _ownerRequestService.GetOwnerRequestByIdAsync(quoteDto.OwnerRequestId)
                ?? throw new Exception("OwnerRequest not found");

            _ = await _receiverQuoteService.GetReceiverQuoteByIdAsync(quoteDto.ReceiverQuoteId)
                ?? throw new Exception("ReceiverQuote not found");

            quote.CreatedBy = quoteDto.CreatedBy;
            quote.OwnerRequestId = quoteDto.OwnerRequestId;
            quote.ReceiverQuoteId = quoteDto.ReceiverQuoteId;

            await _quoteRepository.UpdateAsync(quote);
        }

        public async Task DeleteQuoteAsync(int quoteId)
        {
            _ = await _quoteRepository.GetByIdAsync(quoteId)
                       ?? throw new Exception("Quote not found");

            await _quoteRepository.DeleteAsync(quoteId);
        }
    }
}
