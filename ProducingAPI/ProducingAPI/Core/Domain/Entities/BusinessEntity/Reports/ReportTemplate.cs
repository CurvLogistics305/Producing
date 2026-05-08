using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.Global;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports
{
    public class ReportTemplate : BaseEntity
    {
        [Key]
        public int ReportTemplateId { get; set; }

        [Required]
        public int ReportId { get; set; }

        [ForeignKey(nameof(ReportId))]
        public Report Report { get; set; }

        [Required]
        [MaxLength(200)]
        public string TemplateName { get; set; } // e.g. "Salesperson Summary"

        //[MaxLength(500)]
        //public string FilePath { get; set; } // Path or URL to template file
        // Instead of FilePath, use reference to uploaded AppFile
        public Guid FileId { get; set; }

        [ForeignKey(nameof(FileId))]
        public AppFile File { get; set; }


        [MaxLength(50)]
        public string TemplateEngine { get; set; } = "Razor"; // Razor, Word, Excel, HTML

        public bool IsDefault { get; set; } = false;
    }
}
