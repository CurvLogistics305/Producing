namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.Deduction
{
    public class CreateDeductionDto
    {
        public string Description { get; set; }
        public double Amount { get; set; }
        public DateTime Date { get; set; }
        public DateTime IssueDate { get; set; }
    }
}
