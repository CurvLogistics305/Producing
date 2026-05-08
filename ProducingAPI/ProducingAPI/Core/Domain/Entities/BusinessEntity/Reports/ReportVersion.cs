using ProducingAPI.Core.Domain.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports
{
    public class ReportVersion : BaseEntity
    {
        [Key]
        public int ReportVersionId { get; set; }

        [Required]
        public int ReportId { get; set; }

        [ForeignKey(nameof(ReportId))]
        public Report Report { get; set; }

        public int VersionNumber { get; set; }

        [Required]
        public string DefinitionSnapshotJson { get; set; } // serialized Report + Filters + Templates
    }
}
