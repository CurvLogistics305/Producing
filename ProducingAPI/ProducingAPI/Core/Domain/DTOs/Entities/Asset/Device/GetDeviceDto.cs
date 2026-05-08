namespace ProducingAPI.Core.Domain.DTOs.Entities.Asset.Device
{
    public class GetDeviceDto
    {
        public Guid DeviceId { get; set; }
        public string CustomId { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime LastUpdatedOn { get; set; }
        public bool Deleted { get; set; }
    }
}
