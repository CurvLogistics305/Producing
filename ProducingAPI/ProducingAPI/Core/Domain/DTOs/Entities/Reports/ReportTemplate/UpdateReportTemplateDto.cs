using ProducingAPI.Core.Domain.DTOs.BaseDTO;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportTemplate
{
    public class UpdateReportTemplateDto : BaseEntityDto
    {
        public int ReportTemplateId { get; set; }
        public int ReportId { get; set; }
        public string TemplateName { get; set; }
        public Guid FileId { get; set; }
        public string TemplateEngine { get; set; }
        public bool IsDefault { get; set; }
    }
}
