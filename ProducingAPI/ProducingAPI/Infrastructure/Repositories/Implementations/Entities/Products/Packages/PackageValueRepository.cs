using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Packages;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products.Packages
{
    public class PackageValueRepository(ApplicationDbContext context) : BaseRepository<PackageValue>(context), IPackageValueRepository
    {
    }
}
