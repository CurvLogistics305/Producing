namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RouteStep
{
    public class UpdateRouteStepDto
    {
        public int CountGeoWayPoints { get; set; }

        public string VisitedGeoWayPoints { get; set; }
        public string StepsPolyline { get; set; }
    }
}
