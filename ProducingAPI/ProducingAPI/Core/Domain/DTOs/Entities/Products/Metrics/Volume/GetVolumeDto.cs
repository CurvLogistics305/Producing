namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Volume
{
    public class GetVolumeDto
    {
        public int VolumeId { get; set; }
        public int Value { get; set; }
        public int UnitId { get; set; }  // Injected UnitDto
    }
}
