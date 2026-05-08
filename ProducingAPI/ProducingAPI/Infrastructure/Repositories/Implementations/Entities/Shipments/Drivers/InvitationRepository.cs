using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Drivers;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Drivers;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.Drivers
{
    public class InvitationRepository(ApplicationDbContext context) : BaseRepository<Invitation>(context), IInvitationRepository
    {
    }
}
