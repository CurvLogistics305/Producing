using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportTemplate;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Reports
{
    public interface IReportTemplateService
    {
        Task<GetReportTemplateDto> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateReportTemplateDto dto);
        Task UpdateAsync(int id, UpdateReportTemplateDto dto);
        Task DeleteAsync(int id);
        Task<IEnumerable<GetReportTemplateDto>> GetByReportIdAsync(int reportId);
    }
}
