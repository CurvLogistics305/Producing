namespace ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportVersion
{
    public class CreateReportVersionDto
    {
        public int ReportId { get; set; }
        public int VersionNumber { get; set; }
        public string DefinitionSnapshotJson { get; set; }
    }
}
