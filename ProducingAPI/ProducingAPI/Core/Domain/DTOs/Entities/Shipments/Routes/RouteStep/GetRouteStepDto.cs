namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RouteStep
{
    public class GetRouteStepDto
    {
        public int RouteStepId { get; set; }
        public int CountGeoWayPoints { get; set; }
        public string VisitedGeoWayPoints { get; set; }
        public string StepsPolyline { get; set; }
    }
}
