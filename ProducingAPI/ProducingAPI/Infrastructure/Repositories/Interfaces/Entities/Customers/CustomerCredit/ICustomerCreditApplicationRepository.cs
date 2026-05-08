using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers.CustomerCredit
{
    public interface ICustomerCreditApplicationRepository : IBaseRepository<CustomerCreditApplication>
    {
        Task<CustomerCreditApplication?> GetWithReferencesAsync(int id);

        Task<PaginatedResult<GetCustomerCreditApplicationDto>> GetPagedAsync(CreditApplicationQueryParameters parameters);
        Task<CustomerCreditApplication> FindEntityByIdAsync(int id);
    }
}
