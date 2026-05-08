using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportTemplate;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;
using ProducingAPI.Core.Services.Entities.Interfaces.Reports;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Reports;

namespace ProducingAPI.Core.Services.Entities.Implementations.Reports
{
    public class ReportTemplateService(IReportTemplateRepository templateRepository) : IReportTemplateService
    {
        private readonly IReportTemplateRepository _templateRepository = templateRepository;

        public async Task<GetReportTemplateDto> GetByIdAsync(int id)
        {
            var template = await _templateRepository.GetByIdAsync(id)
                ?? throw new Exception("Report template not found");

            return new GetReportTemplateDto
            {
                ReportTemplateId = template.ReportTemplateId,
                ReportId = template.ReportId,
                TemplateName = template.TemplateName,
                FileId = template.FileId,
                TemplateEngine = template.TemplateEngine,
                IsDefault = template.IsDefault,
                CreatedById = template.CreatedById,
                UpdatedById = template.UpdatedById,
                CreatedDate = template.CreatedDate,
                LastUpdatedOn = template.LastUpdatedOn
            };
        }

        public async Task<IEnumerable<GetReportTemplateDto>> GetByReportIdAsync(int reportId)
        {
            var templates = await _templateRepository.FindAsync(t => t.ReportId == reportId);
            return templates.Select(t => new GetReportTemplateDto
            {
                ReportTemplateId = t.ReportTemplateId,
                ReportId = t.ReportId,
                TemplateName = t.TemplateName,
                FileId = t.FileId,
                TemplateEngine = t.TemplateEngine,
                IsDefault = t.IsDefault,
                CreatedById = t.CreatedById,
                UpdatedById = t.UpdatedById,
                CreatedDate = t.CreatedDate,
                LastUpdatedOn = t.LastUpdatedOn
            });
        }

        public async Task<int> CreateAsync(CreateReportTemplateDto dto)
        {
            var template = new ReportTemplate
            {
                ReportId = dto.ReportId,
                TemplateName = dto.TemplateName,
                FileId = dto.FileId,
                TemplateEngine = dto.TemplateEngine,
                IsDefault = dto.IsDefault,
                CreatedDate = DateTime.UtcNow
            };

            await _templateRepository.AddAsync(template);
            return template.ReportTemplateId;
        }

        public async Task UpdateAsync(int id, UpdateReportTemplateDto dto)
        {
            var template = await _templateRepository.GetByIdAsync(id)
                ?? throw new Exception("Report template not found");

            template.TemplateName = dto.TemplateName;
            template.FileId = dto.FileId;
            template.TemplateEngine = dto.TemplateEngine;
            template.IsDefault = dto.IsDefault;

            template.UpdatedById = dto.UpdatedById;

            await _templateRepository.UpdateAsync(template);
        }

        public async Task DeleteAsync(int id)
        {
            await _templateRepository.DeleteAsync(id);
        }
    }
}
