using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Documents;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Documents
{
    public class DocTypeRepository(ApplicationDbContext context) : BaseRepository<DocType>(context), IDocTypeRepository
    {
    }
}
