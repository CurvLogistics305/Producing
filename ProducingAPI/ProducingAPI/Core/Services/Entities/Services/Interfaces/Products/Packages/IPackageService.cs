using ProducingAPI.Core.Domain.DTOs.Entities.Products.Package;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages
{
    public interface IPackageService
    {
        Task<int> CreatePackageAsync(CreatePackageDto packageDto);
        Task DeletePackageAsync(int packageId);
        Task<List<GetPackageDto>> GetAllPackagesAsync();
        Task<GetPackageDto> GetPackageByIdAsync(int packageId);
        Task UpdatePackageAsync(int packageId, UpdatePackageDto packageDto);
    }
}
