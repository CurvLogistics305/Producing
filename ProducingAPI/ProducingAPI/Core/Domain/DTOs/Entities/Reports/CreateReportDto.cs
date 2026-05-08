namespace ProducingAPI.Core.Domain.DTOs.Entities.Reports
{
    public class CreateReportDto
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string DataSource { get; set; }
        public string DataSourceType { get; set; } = "View";
        public string OutputType { get; set; } = "Grid";
        public bool IsActive { get; set; } = true;

        // Relationships created separately via their own services (Filters/Templates/Permissions)
    }
}
