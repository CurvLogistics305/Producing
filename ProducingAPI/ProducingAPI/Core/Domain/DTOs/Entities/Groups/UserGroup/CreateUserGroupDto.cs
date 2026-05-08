namespace ProducingAPI.Core.Domain.DTOs.Entities.Groups.UserGroup
{
    public class CreateUserGroupDto
    {
        public string UserId { get; set; }
        public int GroupId { get; set; }
        public int PermissionId { get; set; }
    }
}
