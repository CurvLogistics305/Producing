using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Billing;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Payments
{
    public interface IBillingService
    {
        Task<List<GetBillingDto>> GetAllBillingsAsync();
        Task<GetBillingDto> GetBillingByIdAsync(int billingId);
        Task<int> CreateBillingAsync(CreateBillingDto billingDto);
        Task UpdateBillingAsync(int billingId, UpdateBillingDto billingDto);
        Task DeleteBillingAsync(int billingId);

        Task<ICollection<int>> GetBillingIdsByCustomerIdAsync(int customerId);
        Task<List<GetBillingDto>> GetBillingsByCustomerIdAsync(int customerId);
    }
}
