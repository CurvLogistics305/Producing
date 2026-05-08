namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer.Withdrawal.WithdrawalReason
{
    public class GetWithdrawalReasonDto
    {
        public int WithdrawalReasonId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }

        public int WithdrawalId { get; set; }
    }
}
