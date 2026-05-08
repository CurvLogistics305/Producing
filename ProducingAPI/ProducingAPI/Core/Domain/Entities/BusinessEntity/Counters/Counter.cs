using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Counters
{
    public class Counter
    {
        [Key]
        public int CounterId { get; set; }

        [Required]
        public string Name { get; set; }  // e.g. "OrderPO"

        [Required]
        public int CurrentValue { get; set; }
    }
}
