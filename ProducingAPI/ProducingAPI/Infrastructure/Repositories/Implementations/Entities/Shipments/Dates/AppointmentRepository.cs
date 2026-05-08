using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Dates;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Shipments.Dates
{
    public class AppointmentRepository(ApplicationDbContext context) : BaseRepository<Appointment>(context), IAppointmentRepository
    {
    }
}
