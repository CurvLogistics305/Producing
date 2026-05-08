namespace ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportFilter
{
    public class UpdateReportFilterDto
    {
        public int ReportFilterId { get; set; }
        public int ReportId { get; set; }
        public string Name { get; set; }
        public string Label { get; set; }
        public string Type { get; set; }
        public bool IsRequired { get; set; }
        public string DefaultValue { get; set; }
        public string DataSource { get; set; }
        public int DisplayOrder { get; set; }
    }
}
