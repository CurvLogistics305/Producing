namespace ProducingAPI.Core.Domain.DTOs.Entities.Tasks.Link
{
    public class UpdateLinkDto
    {
        public int EntityId { get; set; }
        public string EntityType { get; set; }
        public string ShipmentId { get; set; }
        public string Account { get; set; }
    }
}
