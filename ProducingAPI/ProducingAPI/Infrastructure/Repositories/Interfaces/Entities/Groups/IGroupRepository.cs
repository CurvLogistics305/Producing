using ProducingAPI.Core.Domain.Entities.Global.Groups;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Groups
{
    public interface IGroupRepository : IBaseRepository<Group>
    {
        Task<Group> GetGroupWithRelationsAsync(int groupId);
    }
}
