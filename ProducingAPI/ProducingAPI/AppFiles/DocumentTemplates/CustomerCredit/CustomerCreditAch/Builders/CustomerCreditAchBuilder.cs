using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditAch.DTOs;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers.CustomerCredit;

namespace ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditAch.Builders
{
    public interface ICustomerCreditAchBuilder
    {
        Task<CustomerCreditAchTemplateDataDto> BuildAsync(int customerCreditApplicationId);
    }

    public class CustomerCreditAchBuilder(ICustomerCreditApplicationService customerCreditApplicationService) : ICustomerCreditAchBuilder
    {
        private readonly ICustomerCreditApplicationService _customerCreditApplicationService = customerCreditApplicationService;

        public async Task<CustomerCreditAchTemplateDataDto> BuildAsync(int creditApplicationId)
        {
            var app = await _customerCreditApplicationService.GetByIdAsync(creditApplicationId);

            return new CustomerCreditAchTemplateDataDto
            {
                CompanyName = app.CompanyName,
                TaxIdOrEin = app.EIN,

                ContactName = app.AchContactName,
                ContactPhone = app.AchContactPhone,
                ContactFax = app.AchContactFax,

                AccountType = app.AchAccountType,
                BankName = app.AchBankName,
                BankAddress = app.AchBankAddress,
                RoutingNumber = app.AchRoutingNumber,
                AccountNumber = app.AchAccountNumber,

                AuthorizedName = app.AuthorizedName,
                AuthorizedTitle = app.AuthorizedTitle
            };
        }
    }
}
