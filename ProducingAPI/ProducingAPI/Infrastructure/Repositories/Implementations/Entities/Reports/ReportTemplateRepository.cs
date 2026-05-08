using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Reports;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Reports
{
    public class ReportTemplateRepository(ApplicationDbContext context) : BaseRepository<ReportTemplate>(context), IReportTemplateRepository
    {
    }
}
