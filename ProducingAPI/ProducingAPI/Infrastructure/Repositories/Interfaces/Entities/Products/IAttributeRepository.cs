using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products
{
    public interface IAttributeRepository : IBaseRepository<Core.Domain.Entities.BusinessEntity.Products.Attribute>
    {
        // Additional methods specific to Attribute can be added here
    }
}
