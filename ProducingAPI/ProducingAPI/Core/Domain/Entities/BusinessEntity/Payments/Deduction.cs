using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments
{
    public class Deduction
    {
        [Key]
        public int DeductionId { get; set; }
        public string Description { get; set; }
        public double Amount { get; set; }
        public DateTime Date { get; set; }
        public DateTime IssueDate { get; set; }
    }
}
