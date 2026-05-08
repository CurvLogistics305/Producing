using ProducingAPI.Core.Domain.DTOs.BaseDTO;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Reports
{
    public class UpdateReportDto : BaseEntityDto
    {
        public int ReportId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string DataSource { get; set; }
        public string DataSourceType { get; set; }
        public string OutputType { get; set; }
        public bool IsActive { get; set; }

        // Child records updated via their own endpoints/services
    }
}
