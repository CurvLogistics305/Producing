using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportPermission;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Reports
{
    public interface IReportPermissionService
    {
        Task<GetReportPermissionDto> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateReportPermissionDto dto);
        Task UpdateAsync(int id, UpdateReportPermissionDto dto);
        Task DeleteAsync(int id);
        Task<IEnumerable<GetReportPermissionDto>> GetByReportIdAsync(int reportId);
    }
}
