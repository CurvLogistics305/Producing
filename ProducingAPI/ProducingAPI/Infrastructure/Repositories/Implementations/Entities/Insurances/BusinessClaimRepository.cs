using ProducingAPI.Core.Domain.Entities.BusinessEntity.Insurances;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Insurances;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Insurances
{
    public class BusinessClaimRepository(ApplicationDbContext context) : BaseRepository<BusinessClaim>(context), IBusinessClaimRepository
    {
    }
}
