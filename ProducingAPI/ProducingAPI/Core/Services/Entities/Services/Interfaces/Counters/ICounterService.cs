namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Counters
{
    public interface ICounterService
    {
        Task<int> GetNextPOAsync();
        Task<int> PeekCurrentPOAsync();
        Task InitializePOCounterIfNeededAsync(int seed);
    }
}
