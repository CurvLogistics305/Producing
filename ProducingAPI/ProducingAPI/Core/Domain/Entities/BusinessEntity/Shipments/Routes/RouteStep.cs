using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes
{
    public class RouteStep
    {
        [Key]
        public int RouteStepId { get; set; }
        public int CountGeoWayPoints { get; set; }
        public string VisitedGeoWayPoints { get; set; }
        public string StepsPolyline { get; set; }
    }
}
