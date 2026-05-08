using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities
{
    public class CategoryRepository(ApplicationDbContext context) : BaseRepository<Category>(context), ICategoryRepository
    {
        public Task<bool> ExistsAsync(Expression<Func<Category, bool>> predicate)
        {
            return _context.Categories.AnyAsync(predicate);
        }
    }
}
