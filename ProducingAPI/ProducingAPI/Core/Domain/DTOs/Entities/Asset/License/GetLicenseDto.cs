namespace ProducingAPI.Core.Domain.DTOs.Entities.Asset.License
{
    public class GetLicenseDto
    {
        public int LicenseId { get; set; }
        public string Number { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
    }
}
