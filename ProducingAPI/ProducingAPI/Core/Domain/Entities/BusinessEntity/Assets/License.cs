using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets
{
    public class License
    {
        [Key]
        public int LicenseId { get; set; }
        public string Number { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
    }
}
