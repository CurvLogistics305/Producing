using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Counters;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Counters;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Counters
{
    public class CounterRepository(ApplicationDbContext context) : ICounterRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task InitializeAsync(string name, int startValue)
        {
            if (!await _context.Counters.AnyAsync(c => c.Name == name))
            {
                _context.Counters.Add(new Counter
                {
                    Name = name,
                    CurrentValue = startValue
                });

                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> PeekCurrentAsync(string name)
        {
            var counter = await _context.Counters
                .FirstOrDefaultAsync(c => c.Name == name);

            return counter == null ? throw new Exception($"Counter '{name}' not initialized.") : counter.CurrentValue;
        }

        public async Task<int> GetNextAsync(string name)
        {
            var counter = await _context.Counters
                .FirstOrDefaultAsync(c => c.Name == name) ?? throw new Exception($"Counter '{name}' not initialized.");
            counter.CurrentValue += 1;

            await _context.SaveChangesAsync();

            return counter.CurrentValue;
        }
    }
}
