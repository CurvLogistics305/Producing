using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.ContactInfo;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.ContactInfo
{
    public class CountryRepository(ApplicationDbContext context) : BaseRepository<Country>(context), ICountryRepository
    {
        public async Task<List<Country>> GetCountriesByIds(List<int> countryIds)
        {
            return await _context.Countries
                .Where(c => countryIds.Contains(c.CountryId))
                .ToListAsync();
        }

        //Seeder
        public Task<bool> ExistsAsync(Expression<Func<Country, bool>> predicate)
        {
            return _context.Countries.AnyAsync(predicate);
        }
    }
}
