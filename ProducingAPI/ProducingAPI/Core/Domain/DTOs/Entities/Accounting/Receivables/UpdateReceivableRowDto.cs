namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Receivables
{
    public class UpdateReceivableRowDto
    {
        public bool IsReceived { get; set; }
        public string? ReceivedCheckNumber { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public decimal? ReceivedDiscount { get; set; }
    }
}
