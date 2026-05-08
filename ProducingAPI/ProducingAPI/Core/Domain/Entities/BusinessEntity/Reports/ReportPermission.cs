using ProducingAPI.Core.Domain.Entities.Global;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports
{
    public class ReportPermission
    {
        [Key]
        public int ReportPermissionId { get; set; }

        [Required]
        public int ReportId { get; set; }

        [ForeignKey(nameof(ReportId))]
        public Report Report { get; set; }

        public string UserId { get; set; } // optional direct user access
        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        public string RoleNamesCsv { get; set; } // optional role-based access "Admin,Finance,Manager"

        [Required]
        [MaxLength(50)]
        public string PermissionType { get; set; } = "View"; // View, Edit, Manage

        public bool IsGranted { get; set; } = true;
    }
}
