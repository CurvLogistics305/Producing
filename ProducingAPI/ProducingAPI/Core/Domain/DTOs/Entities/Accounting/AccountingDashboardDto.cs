namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting
{
    public class AccountingDashboardDto
    {
        public int PendingOrders { get; set; }

        public decimal ReceivablesDue { get; set; }

        public decimal PayablesDue { get; set; }

        public int PaidOrdersCount { get; set; }
    }
}
