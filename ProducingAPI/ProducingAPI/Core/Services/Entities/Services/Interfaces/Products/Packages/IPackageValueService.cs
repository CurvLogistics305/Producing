using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.PackageValue;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages
{
    public interface IPackageValueService
    {
        Task<int> CreatePackageValueAsync(CreatePackageValueDto packageValueDto);
        Task DeletePackageValueAsync(int packageValueId);
        Task<List<GetPackageValueDto>> GetAllPackageValuesAsync();
        Task<GetPackageValueDto> GetPackageValueByIdAsync(int packageValueId);
        Task UpdatePackageValueAsync(int packageValueId, UpdatePackageValueDto packageValueDto);
    }
}
