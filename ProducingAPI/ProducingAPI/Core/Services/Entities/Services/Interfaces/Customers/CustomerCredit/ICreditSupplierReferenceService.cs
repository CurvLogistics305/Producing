using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CreditSupplierReference;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit;
using System.Linq.Expressions;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers.CustomerCredit
{
    public interface ICreditSupplierReferenceService
    {
        Task<List<GetCreditSupplierReferenceDto>> GetByCreditAppIdAsync(int creditAppId);
        Task AddReferencesAsync(int creditAppId, IEnumerable<CreateCreditSupplierReferenceDto> dtos);
        Task ReplaceReferencesAsync(int creditAppId, IEnumerable<CreateCreditSupplierReferenceDto> dtos);

        Task<GetCreditSupplierReferenceDto> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateCreditSupplierReferenceDto dto);
        Task UpdateAsync(int id, UpdateCreditSupplierReferenceDto dto);
        Task DeleteAsync(int id);

        Task<List<CreditSupplierReference>> FindAsync(Expression<Func<CreditSupplierReference, bool>> predicate);
    }
}
