using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Temperatures
{
    public class TemperatureStatus
    {
        [Key]
        public int TemperatureStatusId { get; set; }
        [Required]
        public string Status { get; set; }
    }
}
