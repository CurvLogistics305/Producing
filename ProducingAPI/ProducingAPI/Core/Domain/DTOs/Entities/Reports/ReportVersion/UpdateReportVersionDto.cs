using ProducingAPI.Core.Domain.DTOs.BaseDTO;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportVersion
{
    public class UpdateReportVersionDto : BaseEntityDto
    {
        public int ReportVersionId { get; set; }
        public int ReportId { get; set; }
        public int VersionNumber { get; set; }
        public string DefinitionSnapshotJson { get; set; }
    }
}
