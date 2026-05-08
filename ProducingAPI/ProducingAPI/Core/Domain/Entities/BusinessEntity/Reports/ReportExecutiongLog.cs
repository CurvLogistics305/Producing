using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.Global;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports
{
    public class ReportExecutionLog : BaseEntity
    {
        [Key]
        public int ReportExecutionLogId { get; set; }

        [Required]
        public int ReportId { get; set; }

        [ForeignKey(nameof(ReportId))]
        public Report Report { get; set; }

        [Required]
        public string ExecutedById { get; set; }

        [ForeignKey(nameof(ExecutedById))]
        public User ExecutedBy { get; set; }

        public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;

        public string ParametersJson { get; set; }

        public long DurationMs { get; set; }

        public long RowCount { get; set; }

        public bool Success { get; set; } = true;

        [MaxLength(1000)]
        public string ErrorMessage { get; set; }
    }
}
