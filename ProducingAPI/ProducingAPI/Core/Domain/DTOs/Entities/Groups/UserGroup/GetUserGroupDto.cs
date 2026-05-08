namespace ProducingAPI.Core.Domain.DTOs.Entities.Groups.UserGroup
{
    public class GetUserGroupDto
    {
        public string UserId { get; set; }
        public string UserName { get; set; } // Derived from User entity

        public int GroupId { get; set; }
        public string GroupName { get; set; } // Derived from Group entity

        public int PermissionId { get; set; }
        public string PermissionName { get; set; } // Derived from Permission entity
    }
}
