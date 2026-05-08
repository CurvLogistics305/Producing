using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries
{
    public class DeliveryDate
    {
        [Key]
        public int DeliveryDateId { get; set; }
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }
        public bool HasTime { get; set; }

        public int DeliveryId { get; set; }
        [ForeignKey("DeliveryId")]
        public Delivery Delivery { get; set; }
    }
}
