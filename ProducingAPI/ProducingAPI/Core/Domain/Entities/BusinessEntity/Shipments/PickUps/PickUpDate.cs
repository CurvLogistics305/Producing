using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps
{
    public class PickUpDate
    {
        [Key]
        public int PickUpDateId { get; set; }
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }
        public bool HasTime { get; set; }

        public int PickUpId { get; set; }
        [ForeignKey("PickUpId")]
        public PickUp PickUp { get; set; }
    }
}
