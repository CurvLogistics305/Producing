using Microsoft.CodeAnalysis;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Counters
{
    public interface ICounterRepository
    {
        Task<int> GetNextAsync(string name);
        Task<int> PeekCurrentAsync(string name);
        Task InitializeAsync(string name, int startValue);
    }
}
