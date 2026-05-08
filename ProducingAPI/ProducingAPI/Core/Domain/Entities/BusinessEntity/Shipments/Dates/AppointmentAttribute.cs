using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.Global;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates
{
    public class AppointmentAttribute
    {
        [Key]
        public int AppointmentAttributeId { get; set; }

        public int EquipmentId { get; set; }
        [ForeignKey("EquipmentId")]
        public Equipment Equipment { get; set; }

        public int CarrierId { get; set; }
        [ForeignKey("CarrierId")]
        public Carrier Carrier { get; set; }

        public int DirectionId { get; set; }
        [ForeignKey("DirectionId")]
        public Direction Direction { get; set; }

        public string TypeInfo { get; set; }
        public string ServiceType { get; set; }
        public string TrailerType { get; set; }

        public ICollection<Note> Notes { get; set; }
        public ICollection<AppointmentService> AppointmentServices { get; set; }
        public ICollection<User> People { get; set; }
        public ICollection<Order> Orders { get; set; }
    }
}
