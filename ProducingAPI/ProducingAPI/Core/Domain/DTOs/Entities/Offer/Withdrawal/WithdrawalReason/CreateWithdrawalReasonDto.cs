namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer.Withdrawal.WithdrawalReason
{
    public class CreateWithdrawalReasonDto
    {
        public string Key { get; set; }
        public string Value { get; set; }

        public int WithdrawalId { get; set; }
    }
}
