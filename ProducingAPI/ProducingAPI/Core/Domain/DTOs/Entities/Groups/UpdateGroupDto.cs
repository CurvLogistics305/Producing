namespace ProducingAPI.Core.Domain.DTOs.Entities.Groups
{
    public class UpdateGroupDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Deleted { get; set; }
    }
}
