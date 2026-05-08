using ProducingAPI.Core.Domain.Entities.BusinessEntity.Tags;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities
{
    public class TagRepository(ApplicationDbContext context) : BaseRepository<Tag>(context), ITagRepository
    {
    }
}
