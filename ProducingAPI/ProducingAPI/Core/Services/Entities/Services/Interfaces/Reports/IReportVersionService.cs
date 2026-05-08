using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportContracts_SQL;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportVersion;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Reports
{
    public interface IReportVersionService
    {
        Task<GetReportVersionDto> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateReportVersionDto dto);
        Task UpdateAsync(int id, UpdateReportVersionDto dto);
        Task DeleteAsync(int id);
        Task<IEnumerable<GetReportVersionDto>> GetByReportIdAsync(int reportId);

        ReportDefinitionModel ApplyFilters(string userId, Guid datasetId, List<FilterDef> filters);
    }
}
