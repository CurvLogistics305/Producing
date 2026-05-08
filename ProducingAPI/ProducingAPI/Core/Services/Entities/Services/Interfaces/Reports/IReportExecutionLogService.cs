using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportExecutionLog;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Reports
{
    public interface IReportExecutionLogService
    {
        Task<GetReportExecutionLogDto> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateReportExecutionLogDto dto);
        Task<IEnumerable<GetReportExecutionLogDto>> GetByReportIdAsync(int reportId);
    }
}
