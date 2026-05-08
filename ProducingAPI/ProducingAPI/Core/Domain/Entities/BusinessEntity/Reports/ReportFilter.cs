using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports
{
    public class ReportFilter
    {
        [Key]
        public int ReportFilterId { get; set; }

        [Required]
        public int ReportId { get; set; }

        [ForeignKey(nameof(ReportId))]
        public Report Report { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } // e.g. "StartDate"

        [MaxLength(150)]
        public string Label { get; set; } // e.g. "Beginning Entry"

        [Required]
        [MaxLength(50)]
        public string Type { get; set; } // "text", "number", "date", "dropdown"

        public bool IsRequired { get; set; } = false;

        [MaxLength(300)]
        public string DefaultValue { get; set; }

        [MaxLength(500)]
        public string DataSource { get; set; } // Optional lookup query or API endpoint

        public int DisplayOrder { get; set; } = 0;
    }
}
