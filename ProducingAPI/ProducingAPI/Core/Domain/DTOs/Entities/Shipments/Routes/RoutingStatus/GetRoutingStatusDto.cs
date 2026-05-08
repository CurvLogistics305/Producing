namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RoutingStatus
{
    public class GetRoutingStatusDto
    {
        public int RoutingStatusId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
