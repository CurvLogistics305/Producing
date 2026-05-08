using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportExecutionLog;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;
using ProducingAPI.Core.Services.Entities.Interfaces.Reports;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Reports;

namespace ProducingAPI.Core.Services.Entities.Implementations.Reports
{
    public class ReportExecutionLogService(IReportExecutionLogRepository logRepository) : IReportExecutionLogService
    {
        private readonly IReportExecutionLogRepository _logRepository = logRepository;

        public async Task<GetReportExecutionLogDto> GetByIdAsync(int id)
        {
            var log = await _logRepository.GetByIdAsync(id)
                ?? throw new Exception("Execution log not found");

            return new GetReportExecutionLogDto
            {
                ReportExecutionLogId = log.ReportExecutionLogId,
                ReportId = log.ReportId,
                ExecutedById = log.ExecutedById,
                ExecutedAt = log.ExecutedAt,
                ParametersJson = log.ParametersJson,
                DurationMs = log.DurationMs,
                RowCount = log.RowCount,
                Success = log.Success,
                ErrorMessage = log.ErrorMessage,
                CreatedById = log.CreatedById,
                UpdatedById = log.UpdatedById,
                CreatedDate = log.CreatedDate,
                LastUpdatedOn = log.LastUpdatedOn
            };
        }

        public async Task<IEnumerable<GetReportExecutionLogDto>> GetByReportIdAsync(int reportId)
        {
            var logs = await _logRepository.FindAsync(l => l.ReportId == reportId);
            return logs.Select(l => new GetReportExecutionLogDto
            {
                ReportExecutionLogId = l.ReportExecutionLogId,
                ReportId = l.ReportId,
                ExecutedById = l.ExecutedById,
                ExecutedAt = l.ExecutedAt,
                ParametersJson = l.ParametersJson,
                DurationMs = l.DurationMs,
                RowCount = l.RowCount,
                Success = l.Success,
                ErrorMessage = l.ErrorMessage,

                CreatedById = l.CreatedById,
                UpdatedById = l.UpdatedById,
                CreatedDate = l.CreatedDate,
                LastUpdatedOn = l.LastUpdatedOn
            });
        }

        public async Task<int> CreateAsync(CreateReportExecutionLogDto dto)
        {
            var log = new ReportExecutionLog
            {
                ReportId = dto.ReportId,
                ExecutedById = dto.ExecutedById,
                ExecutedAt = dto.ExecutedAt,
                ParametersJson = dto.ParametersJson,
                DurationMs = dto.DurationMs,
                RowCount = dto.RowCount,
                Success = dto.Success,
                ErrorMessage = dto.ErrorMessage,
                CreatedDate = DateTime.UtcNow
            };

            await _logRepository.AddAsync(log);
            return log.ReportExecutionLogId;
        }
    }
}
