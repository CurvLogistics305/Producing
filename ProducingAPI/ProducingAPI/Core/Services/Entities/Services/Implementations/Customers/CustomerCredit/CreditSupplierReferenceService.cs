using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CreditSupplierReference;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers.CustomerCredit;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers.CustomerCredit;
using System.Linq.Expressions;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Customers.CustomerCredit
{
    public class CreditSupplierReferenceService(ICreditSupplierReferenceRepository creditSupplierReferenceRepository) : ICreditSupplierReferenceService
    {
        private readonly ICreditSupplierReferenceRepository _creditSupplierReferenceRepository = creditSupplierReferenceRepository;

        public async Task<List<GetCreditSupplierReferenceDto>> GetByCreditAppIdAsync(int creditAppId)
        {
            var refs = await _creditSupplierReferenceRepository.FindAsync(r => r.CustomerCreditApplicationId == creditAppId);

            return [.. refs.Select(r => new GetCreditSupplierReferenceDto
            {
                CreditSupplierReferenceId = r.CreditSupplierReferenceId,
                SupplierName = r.SupplierName,
                SupplierAddress = r.SupplierAddress,
                City = r.City,
                State = r.State,
                CustomerCreditApplicationId = r.CustomerCreditApplicationId
            })];
        }

        public async Task AddReferencesAsync(int creditAppId, IEnumerable<CreateCreditSupplierReferenceDto> dtos)
        {
            foreach (var dto in dtos)
            {
                var entity = new CreditSupplierReference
                {
                    SupplierName = dto.SupplierName,
                    SupplierAddress = dto.SupplierAddress,
                    City = dto.City,
                    State = dto.State,
                    CustomerCreditApplicationId = creditAppId
                };

                await _creditSupplierReferenceRepository.AddAsync(entity);
            }
        }

        public async Task ReplaceReferencesAsync(int creditAppId, IEnumerable<CreateCreditSupplierReferenceDto> dtos)
        {
            var existing = await _creditSupplierReferenceRepository.FindAsync(r => r.CustomerCreditApplicationId == creditAppId);

            foreach (var e in existing)
                await _creditSupplierReferenceRepository.DeleteAsync(e.CreditSupplierReferenceId);

            await AddReferencesAsync(creditAppId, dtos);
        }

        public async Task<GetCreditSupplierReferenceDto> GetByIdAsync(int id)
        {
            var entity = await _creditSupplierReferenceRepository.GetByIdAsync(id)
                         ?? throw new Exception("Supplier reference not found");

            return new GetCreditSupplierReferenceDto
            {
                CreditSupplierReferenceId = entity.CreditSupplierReferenceId,
                SupplierName = entity.SupplierName,
                SupplierAddress = entity.SupplierAddress,
                City = entity.City,
                State = entity.State,
                CustomerCreditApplicationId = entity.CustomerCreditApplicationId
            };
        }

        public async Task<int> CreateAsync(CreateCreditSupplierReferenceDto dto)
        {
            var entity = new CreditSupplierReference
            {
                SupplierName = dto.SupplierName,
                SupplierAddress = dto.SupplierAddress,
                City = dto.City,
                State = dto.State,
                CustomerCreditApplicationId = dto.CustomerCreditApplicationId.Value
            };

            await _creditSupplierReferenceRepository.AddAsync(entity);
            return entity.CreditSupplierReferenceId;
        }

        public async Task UpdateAsync(int id, UpdateCreditSupplierReferenceDto dto)
        {
            var entity = await _creditSupplierReferenceRepository.GetByIdAsync(id)
                         ?? throw new Exception("Supplier reference not found");

            entity.SupplierName = dto.SupplierName;
            entity.SupplierAddress = dto.SupplierAddress;
            entity.City = dto.City;
            entity.State = dto.State;

            await _creditSupplierReferenceRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _creditSupplierReferenceRepository.GetByIdAsync(id)
                         ?? throw new Exception("Supplier reference not found");

            await _creditSupplierReferenceRepository.DeleteAsync(id);
        }

        public async Task<List<CreditSupplierReference>> FindAsync(Expression<Func<CreditSupplierReference, bool>> predicate)
        {
            return [.. (await _creditSupplierReferenceRepository.FindAsync(predicate))];
        }
    }
}
