namespace ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportPermission
{
    public class CreateReportPermissionDto
    {
        public int ReportId { get; set; }
        public string UserId { get; set; }
        public string RoleNamesCsv { get; set; }
        public string PermissionType { get; set; } = "View";
        public bool IsGranted { get; set; } = true;
    }
}
