using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments
{
    public class Currency
    {
        [Key]
        public int CurrencyId { get; set; }

        public string Key { get; set; }
        public string Value { get; set; }
    }
}
