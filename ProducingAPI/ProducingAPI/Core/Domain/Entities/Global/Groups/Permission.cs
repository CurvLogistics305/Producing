using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.Global.Groups
{
    public class Permission
    {
        [Key]
        public int PermissionId { get; set; }
        public string Name { get; set; }
    }
}
