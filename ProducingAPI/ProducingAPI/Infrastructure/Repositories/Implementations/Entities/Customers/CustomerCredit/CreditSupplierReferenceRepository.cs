using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers.CustomerCredit;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Customers.CustomerCredit
{
    public class CreditSupplierReferenceRepository(ApplicationDbContext context)
                : BaseRepository<CreditSupplierReference>(context), ICreditSupplierReferenceRepository
    {
    }
}
