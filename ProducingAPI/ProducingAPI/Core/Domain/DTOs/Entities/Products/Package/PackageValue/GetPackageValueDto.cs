namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.PackageValue
{
    public class GetPackageValueDto
    {
        public int PackageValueId { get; set; }
        public string Currency { get; set; }
        public double Amount { get; set; }
    }
}
