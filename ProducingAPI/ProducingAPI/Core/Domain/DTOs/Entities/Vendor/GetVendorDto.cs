namespace ProducingAPI.Core.Domain.DTOs.Entities.Vendor
{
    public class GetVendorDto
    {
        public int VendorId { get; set; }
        public string Name { get; set; }
        public int ContactInfoId { get; set; }  // Injected ContactInfo DTO
    }
}