namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.Lane
{
    public class GetLaneDto
    {
        public int LaneId { get; set; }
        public string Start { get; set; }
        public string End { get; set; }
    }
}
