using ProducingAPI.Core.Domain.Entities.BusinessEntity;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities
{
    public class CommentRepository(ApplicationDbContext context) : BaseRepository<Comment>(context), ICommentRepository
    {
    }
}
