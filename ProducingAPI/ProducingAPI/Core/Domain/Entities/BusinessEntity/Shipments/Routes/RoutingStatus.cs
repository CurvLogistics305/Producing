using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes
{
    public class RoutingStatus
    {
        [Key]
        public int RoutingStatusId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
