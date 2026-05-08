using ProducingAPI.Core.Domain.DTOs.Entities.Accounts.AccountDetail;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounts
{
    public class CreateAccountDto
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public int? AccountDetailId { get; set; }
        public CreateAccountDetailDto AccountDetail { get; set; }
    }
}
