using ProducingAPI.Core.Domain.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports
{
    public class Report : BaseEntity
    {
        [Key]
        public int ReportId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } // e.g. "Salesperson Report"

        [MaxLength(200)]
        public string Category { get; set; } // e.g. "Sales", "Accounting"

        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        [MaxLength(200)]
        public string DataSource { get; set; } // View name or Stored Procedure

        [Required]
        [MaxLength(50)]
        public string DataSourceType { get; set; } = "View"; // or "StoredProcedure"

        [MaxLength(100)]
        public string OutputType { get; set; } = "Grid"; // Grid, PDF, Excel

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<ReportFilter> Filters { get; set; } = new List<ReportFilter>();
        public ICollection<ReportTemplate> Templates { get; set; } = new List<ReportTemplate>();
        public ICollection<ReportPermission> Permissions { get; set; } = new List<ReportPermission>();
        public ICollection<ReportVersion> Versions { get; set; } = new List<ReportVersion>();
        public ICollection<ReportExecutionLog> Executions { get; set; } = new List<ReportExecutionLog>();
    }
}
