namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer.Withdrawal
{
    public class CreateWithdrawalDto
    {
        public string Message { get; set; }
        public ICollection<int> WithdrawalReasonIds { get; set; }
    }
}