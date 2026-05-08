using ProducingAPI.Core.Domain.Entities.BusinessEntity;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        Task<bool> ExistsAsync(Expression<Func<Category, bool>> predicate);
        // Additional methods specific to Category can be added here
    }
}
