using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers
{
    public class CarrierService
    {
        [Key]
        public string ServiceId { get; set; }
        public string ServiceCode { get; set; }
        public bool Deleted { get; set; }
    }
}
