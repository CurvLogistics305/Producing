using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Loads
{
    public class Load
    {
        [Key]
        public string LoadId { get; set; }

        [Required]
        public string LoadReference { get; set; }

        [Required]
        public string LoadInfo { get; set; }

        [Required]
        public string LoadGroup { get; set; }

        [Required]
        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        public int ShipmentId { get; set; }
        [ForeignKey("ShipmentId")]
        public Shipment Shipment { get; set; }
    }
}
