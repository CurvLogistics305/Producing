using ProducingAPI.Core.Domain.DTOs.BaseDTO;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportExecutionLog
{
    public class UpdateReportExecutionLogDto : BaseEntityDto
    {
        public int ReportExecutionLogId { get; set; }
        public int ReportId { get; set; }
        public string ExecutedById { get; set; }
        public DateTime ExecutedAt { get; set; }
        public string ParametersJson { get; set; }
        public long DurationMs { get; set; }
        public long RowCount { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
    }
}
