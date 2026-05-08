using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Tasks
{
    public class Link
    {
        [Key]
        public int LinkId { get; set; }
        public int EntityId { get; set; }
        public string EntityType { get; set; }
        public string ShipmentId { get; set; }  // Use a general property name instead of shipmentId/accountId
        public string Account { get; set; }
    }
}
