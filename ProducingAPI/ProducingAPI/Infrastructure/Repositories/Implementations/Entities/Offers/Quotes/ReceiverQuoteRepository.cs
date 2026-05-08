using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Quotes;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers.Quotes;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Offers.Quotes
{
    public class ReceiverQuoteRepository(ApplicationDbContext context) : BaseRepository<ReceiverQuote>(context), IReceiverQuoteRepository
    {
    }
}
