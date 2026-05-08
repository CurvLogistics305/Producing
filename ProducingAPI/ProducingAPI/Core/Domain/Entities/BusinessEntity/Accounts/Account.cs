using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts
{
    public class Account
    {
        [Key]
        public int AccountId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Type { get; set; }

        public int? AccountDetailId { get; set; }
        [ForeignKey("AccountDetailId")]
        public AccountDetail AccountDetail { get; set; }
    }
}
