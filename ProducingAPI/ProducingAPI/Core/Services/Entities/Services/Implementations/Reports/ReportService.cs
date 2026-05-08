using ProducingAPI.Core.Domain.DTOs.Entities.Reports;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;
using ProducingAPI.Core.Services.Entities.Interfaces.Reports;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Reports;

namespace ProducingAPI.Core.Services.Entities.Implementations.Reports
{
    public class ReportService(IReportRepository reportRepository) : IReportService
    {
        private readonly IReportRepository _reportRepository = reportRepository;

        public async Task<GetReportDto> GetReportByIdAsync(int reportId)
        {
            var report = await _reportRepository.GetReportWithDetailsAsync(reportId)
                ?? throw new Exception("Report not found");

            return new GetReportDto
            {
                ReportId = report.ReportId,
                Name = report.Name,
                Category = report.Category,
                Description = report.Description,
                DataSource = report.DataSource,
                DataSourceType = report.DataSourceType,
                OutputType = report.OutputType,
                IsActive = report.IsActive,

                CreatedById = report.CreatedById,
                UpdatedById = report.UpdatedById,
                CreatedDate = report.CreatedDate,
                LastUpdatedOn = report.LastUpdatedOn
            };
        }

        public async Task<PaginatedResult<GetReportDto>> GetReportsPaginatedAsync(ReportQueryParameters parameters)
        {
            return await _reportRepository.GetReportsPaginatedAsync(parameters);
        }

        public async Task<int> CreateReportAsync(CreateReportDto dto)
        {
            var report = new Report
            {
                Name = dto.Name,
                Category = dto.Category,
                Description = dto.Description,
                DataSource = dto.DataSource,
                DataSourceType = dto.DataSourceType,
                OutputType = dto.OutputType,
                IsActive = dto.IsActive
            };

            await _reportRepository.AddAsync(report);
            return report.ReportId;
        }

        public async Task UpdateReportAsync(int reportId, UpdateReportDto dto)
        {
            var report = await _reportRepository.GetByIdAsync(reportId)
                ?? throw new Exception("Report not found");

            report.Name = dto.Name;
            report.Category = dto.Category;
            report.Description = dto.Description;
            report.DataSource = dto.DataSource;
            report.DataSourceType = dto.DataSourceType;
            report.OutputType = dto.OutputType;
            report.IsActive = dto.IsActive;

            report.UpdatedById = dto.UpdatedById;

            await _reportRepository.UpdateAsync(report);
        }

        public async Task DeleteReportAsync(int reportId)
        {
            await _reportRepository.DeleteAsync(reportId);
        }
    }
}
