using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Dates;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.Dates
{
    public class OriginalAppointmentDateRepository(ApplicationDbContext context) : BaseRepository<OriginalAppointmentDate>(context), IOriginalAppointmentDateRepository
    {
    }
}
