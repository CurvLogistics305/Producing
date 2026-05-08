namespace ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportPermission
{
    public class UpdateReportPermissionDto
    {
        public int ReportPermissionId { get; set; }
        public int ReportId { get; set; }
        public string UserId { get; set; }
        public string RoleNamesCsv { get; set; }
        public string PermissionType { get; set; }
        public bool IsGranted { get; set; }
    }
}
