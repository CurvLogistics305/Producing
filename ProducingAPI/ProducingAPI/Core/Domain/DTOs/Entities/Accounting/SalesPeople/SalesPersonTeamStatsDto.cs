namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.SalesPeople
{
    public class SalesPersonTeamStatsDto
    {
        public string SalesPersonId { get; set; } = string.Empty;
        public string SalesPersonName { get; set; } = string.Empty;
        public int TotalOrderCount { get; set; }
        public int ActiveOrderCount { get; set; }
        public int VoidedCount { get; set; }
        public int CancelledCount { get; set; }
        public decimal LossRatePct { get; set; }
        /// <summary>Orders created by this person that were never shared with anyone.</summary>
        public int AloneOrderCount { get; set; }
        /// <summary>Orders this person was invited into via OrderShare (they did not create them).</summary>
        public int ParticipatingOrderCount { get; set; }
    }
}
