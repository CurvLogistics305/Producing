namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer.Withdrawal
{
    public class GetWithdrawalDto
    {
        public int WithdrawalId { get; set; }
        public string Message { get; set; }
        public ICollection<int> WithdrawalReasonIds { get; set; }
    }
}
