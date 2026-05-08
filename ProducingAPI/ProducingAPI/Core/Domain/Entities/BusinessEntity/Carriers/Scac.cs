using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers
{
    //Standard Carrier Alpha Code
    public class Scac
    {
        [Key]
        public string ScacId { get; set; }
        public string ScacCode { get; set; }
        public bool Deleted { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime LastUpdatedOn { get; set; }
    }
}
