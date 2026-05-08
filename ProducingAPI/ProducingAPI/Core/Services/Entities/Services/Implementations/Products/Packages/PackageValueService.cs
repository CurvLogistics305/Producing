using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.PackageValue;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Packages;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Packages
{
    public class PackageValueService(IPackageValueRepository packageValueRepository) : IPackageValueService
    {
        private readonly IPackageValueRepository _packageValueRepository = packageValueRepository;

        public async Task<GetPackageValueDto> GetPackageValueByIdAsync(int packageValueId)
        {
            var packageValue = await _packageValueRepository.GetByIdAsync(packageValueId);

            return packageValue == null
                ? throw new Exception("PackageValue not found")
                : new GetPackageValueDto
                {
                    PackageValueId = packageValue.PackageValueId,
                    Currency = packageValue.Currency,
                    Amount = packageValue.Amount
                };
        }

        public async Task<List<GetPackageValueDto>> GetAllPackageValuesAsync()
        {
            var packageValues = await _packageValueRepository.GetAllAsync();

            return packageValues.Select(pv => new GetPackageValueDto
            {
                PackageValueId = pv.PackageValueId,
                Currency = pv.Currency,
                Amount = pv.Amount
            }).ToList();
        }

        public async Task<int> CreatePackageValueAsync(CreatePackageValueDto packageValueDto)
        {
            var packageValue = new PackageValue
            {
                Currency = packageValueDto.Currency,
                Amount = packageValueDto.Amount
            };

            await _packageValueRepository.AddAsync(packageValue);

            return packageValue.PackageValueId;
        }

        public async Task UpdatePackageValueAsync(int packageValueId, UpdatePackageValueDto packageValueDto)
        {
            var packageValue = await _packageValueRepository.GetByIdAsync(packageValueId) ??
                throw new Exception("PackageValue not found");

            packageValue.Currency = packageValueDto.Currency;
            packageValue.Amount = packageValueDto.Amount;

            await _packageValueRepository.UpdateAsync(packageValue);
        }

        public async Task DeletePackageValueAsync(int packageValueId)
        {
            await _packageValueRepository.DeleteAsync(packageValueId);
        }
    }
}
