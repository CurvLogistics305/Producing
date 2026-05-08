namespace ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportExecutionLog
{
    public class CreateReportExecutionLogDto
    {
        public int ReportId { get; set; }
        public string ExecutedById { get; set; }
        public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
        public string ParametersJson { get; set; }
        public long DurationMs { get; set; }
        public long RowCount { get; set; }
        public bool Success { get; set; } = true;
        public string ErrorMessage { get; set; }
    }
}
