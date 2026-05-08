using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Carriers;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Carriers
{
    public class AuthorityRepository(ApplicationDbContext context) : BaseRepository<Authority>(context), IAuthorityRepository
    {
    }
}
