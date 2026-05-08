using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities
{
    public class AttributeRepository : BaseRepository<Core.Domain.Entities.BusinessEntity.Products.Attribute>, IAttributeRepository
    {
        public AttributeRepository(ApplicationDbContext context) : base(context)
        {
        }

        // Additional methods specific to Attribute can be implemented here
    }
}
