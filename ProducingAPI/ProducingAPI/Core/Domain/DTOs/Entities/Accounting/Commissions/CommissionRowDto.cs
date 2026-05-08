namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Commissions
{
    public class CommissionRowDto
    {
        public int OrderId { get; set; }

        public int? DocumentNumber { get; set; }

        public DateTime ShipDate { get; set; }

        public string SalesPersonId { get; set; } = null!;
        public string SalesPersonName { get; set; } = null!;

        public decimal TotalSale { get; set; }
        public decimal TotalCost { get; set; }

        public decimal CommissionRate { get; set; }
        public decimal CommissionAmount { get; set; }

        public decimal RunningTotal { get; set; }

        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = null!;
    }
    //public class CommissionRowDto
    //{
    //    public int OrderId { get; set; }

    //    public string DocumentNumber { get; set; } = null!; // TODO confirm mapping

    //    public DateTime ShipDate { get; set; }

    //    public string SalesPersonId { get; set; }
    //    public string SalesPersonName { get; set; } = null!;

    //    public decimal AmountReceived { get; set; }

    //    public decimal TotalSale { get; set; }
    //    public decimal TotalCost { get; set; }

    //    public decimal CommissionRate { get; set; } // 30 = 30%
    //    public decimal CommissionAmount { get; set; }

    //    public bool IsPaid { get; set; }
    //    public DateTime? PaidDate { get; set; }

    //    public decimal? GrossProfit { get; set; }

    //    public int CustomerId { get; set; }
    //    public string CustomerName { get; set; } = null!;

    //    public string? Comment { get; set; }
    //}
}
