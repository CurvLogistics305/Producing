using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportFilter;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Reports
{
    public interface IReportFilterService
    {
        Task<GetReportFilterDto> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateReportFilterDto dto);
        Task UpdateAsync(int id, UpdateReportFilterDto dto);
        Task DeleteAsync(int id);
        Task<IEnumerable<GetReportFilterDto>> GetByReportIdAsync(int reportId);
    }
}
