using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.LtlShipmentServiceWrapper
{
    public class LtlShipmentServiceWrapper
    {
        [Key]
        public int LtlShipmentServiceWrapperId { get; set; }
        public string LtlShipmentService { get; set; }
        public string Operation { get; set; }
    }
}
