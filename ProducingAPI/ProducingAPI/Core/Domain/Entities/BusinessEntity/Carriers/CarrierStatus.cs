using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers
{
    public class CarrierStatus
    {
        [Key]
        public int CarrierStatusId { get; set; }
        public string StatusName { get; set; }
        public string Notes { get; set; }
    }
}
