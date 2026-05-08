using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Withdrawals
{
    public class Withdrawal
    {
        [Key]
        public int WithdrawalId { get; set; }
        public string Message { get; set; }

        public ICollection<WithdrawalReason> Reasons { get; set; }
    }
}
