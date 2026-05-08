namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting
{
    public class SendShipperConfirmationEmailDto
    {
        public int OrderId { get; set; }
        public int VendorCustomerId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public List<string> ToEmails { get; set; } = [];
        public List<string> CcEmails { get; set; } = [];
        public string Message { get; set; } = string.Empty;
        public int? DocumentInstanceId { get; set; }
        public string? ReplyToEmail { get; set; }
    }
}
