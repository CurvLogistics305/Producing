using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers
{
    public class OfferService
    {
        [Key]
        public int ServiceId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
