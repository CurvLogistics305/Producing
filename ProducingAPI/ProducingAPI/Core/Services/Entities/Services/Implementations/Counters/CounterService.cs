using ProducingAPI.Core.Services.Entities.Services.Interfaces.Counters;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Counters;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Counters
{
    public class CounterService(ICounterRepository counterRepo) : ICounterService
    {
        private readonly ICounterRepository _counterRepo = counterRepo;

        private const string PO_COUNTER = "OrderPO";

        public async Task InitializePOCounterIfNeededAsync(int seed)
        {
            await _counterRepo.InitializeAsync(PO_COUNTER, seed);
        }

        public async Task<int> GetNextPOAsync()
        {
            return await _counterRepo.GetNextAsync(PO_COUNTER);
        }

        public async Task<int> PeekCurrentPOAsync()
        {
            return await _counterRepo.PeekCurrentAsync(PO_COUNTER);
        }
    }
}
