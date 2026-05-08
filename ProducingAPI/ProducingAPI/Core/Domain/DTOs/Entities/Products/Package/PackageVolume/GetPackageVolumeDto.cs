namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.PackageVolume
{
    public class GetPackageVolumeDto
    {
        public int PackageVolumeId { get; set; }
        public double Amount { get; set; }
        public string Unit { get; set; }
    }
}
