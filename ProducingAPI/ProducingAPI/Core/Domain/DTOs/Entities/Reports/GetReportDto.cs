using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportFilter;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportPermission;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportTemplate;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Reports
{
    public class GetReportDto : BaseEntityDto
    {
        public int ReportId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string DataSource { get; set; }
        public string DataSourceType { get; set; }
        public string OutputType { get; set; }
        public bool IsActive { get; set; }

        // Read-friendly shape for UI
        public List<GetReportFilterDto> Filters { get; set; } = [];
        public List<GetReportTemplateDto> Templates { get; set; } = [];
        public List<GetReportPermissionDto> Permissions { get; set; } = [];
    }
}
