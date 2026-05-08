using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Reports;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Reports
{
    public class ReportExecutionLogRepository(ApplicationDbContext context) : BaseRepository<ReportExecutionLog>(context), IReportExecutionLogRepository
    {
    }
}
