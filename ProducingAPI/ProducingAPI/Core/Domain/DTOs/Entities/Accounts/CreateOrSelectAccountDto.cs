using ProducingAPI.Core.Domain.DTOs.Entities.Accounts.AccountDetail;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounts
{
    public class CreateOrSelectAccountDto
    {
        public int? AccountId { get; set; }

        public string Name { get; set; }
        public string Type { get; set; }
        public int? AccountDetailId { get; set; }
        public CreateAccountDetailDto AccountDetail { get; set; }
    }
}
