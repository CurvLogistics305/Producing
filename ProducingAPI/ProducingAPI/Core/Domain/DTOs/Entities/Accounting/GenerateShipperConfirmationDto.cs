namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting
{
    public class GenerateShipperConfirmationDto
    {
        public int OrderId { get; set; }
        public int VendorCustomerId { get; set; }
        public string UserId { get; set; } = string.Empty;
    }
}
