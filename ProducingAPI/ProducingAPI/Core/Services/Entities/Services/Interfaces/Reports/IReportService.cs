using ProducingAPI.Core.Domain.DTOs.Entities.Reports;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Reports
{
    public interface IReportService
    {
        Task<GetReportDto> GetReportByIdAsync(int reportId);
        Task<PaginatedResult<GetReportDto>> GetReportsPaginatedAsync(ReportQueryParameters parameters);
        Task<int> CreateReportAsync(CreateReportDto dto);
        Task UpdateReportAsync(int reportId, UpdateReportDto dto);
        Task DeleteReportAsync(int reportId);
    }
}
