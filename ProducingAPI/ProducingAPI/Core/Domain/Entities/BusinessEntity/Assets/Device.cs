using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets
{
    public class Device
    {
        [Key]
        public Guid DeviceId { get; set; }
        //To be defined CustomId ?
        public string CustomId { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime LastUpdatedOn { get; set; }
        public bool Deleted { get; set; }
    }
}
