using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Customers
{
    public class CustomerStatusRepository(ApplicationDbContext context) : BaseRepository<CustomerStatus>(context), ICustomerStatusRepository
    {
    }
}
