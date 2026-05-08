namespace ProducingAPI.Core.Domain.DTOs.Entities.Load
{
    public class GetLoadDto
    {
        public string LoadId { get; set; }
        public string LoadReference { get; set; }
        public string LoadInfo { get; set; }
        public string LoadGroup { get; set; }
        public int CustomerId { get; set; }
        public int ShipmentId { get; set; }
    }
}