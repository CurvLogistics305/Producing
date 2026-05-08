namespace ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportTemplate
{
    public class CreateReportTemplateDto
    {
        public int ReportId { get; set; }
        public string TemplateName { get; set; }
        public Guid FileId { get; set; }
        public string TemplateEngine { get; set; } = "Razor";
        public bool IsDefault { get; set; } = false;
    }
}
