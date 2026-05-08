using ProducingAPI.Core.Domain.DTOs.Entities.Reports;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Reports
{
    public interface IReportRepository : IBaseRepository<Report>
    {
        Task<PaginatedResult<GetReportDto>> GetReportsPaginatedAsync(ReportQueryParameters parameters);
        Task<Report> GetReportWithDetailsAsync(int reportId);
    }
}
