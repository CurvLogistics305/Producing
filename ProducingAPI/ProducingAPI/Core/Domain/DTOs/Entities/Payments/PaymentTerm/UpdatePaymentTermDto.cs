namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.PaymentTerm
{
    public class UpdatePaymentTermDto
    {
        public string Name { get; set; }
        public string Terms { get; set; }

        public string PaymentTermType { get; set; }
        public bool Default { get; set; }

        public int PaymentMethodId { get; set; }
        public int DaysToPay { get; set; }

        public string Category { get; set; }
        public bool Active { get; set; }
        public bool Deleted { get; set; }
    }
}
