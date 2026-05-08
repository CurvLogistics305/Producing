using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Withdrawals
{
    public class WithdrawalReason
    {
        [Key]
        public int WithdrawalReasonId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }

        public int WithdrawalId { get; set; }
        [ForeignKey("WithdrawalId")]
        public Withdrawal Withdrawal { get; set; }
    }
}
