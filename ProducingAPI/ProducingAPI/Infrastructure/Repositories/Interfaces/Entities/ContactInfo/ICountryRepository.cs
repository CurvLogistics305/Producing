using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.ContactInfo
{
    public interface ICountryRepository : IBaseRepository<Country>
    {
        Task<List<Country>> GetCountriesByIds(List<int> countryIds);

        //Seeder
        Task<bool> ExistsAsync(Expression<Func<Country, bool>> predicate);
    }
}
