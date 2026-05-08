using ProducingAPI.Core.Domain.DTOs.Entities.Asset.License;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Asset
{
    public interface ILicenseService
    {
        Task<int> CreateLicenseAsync(CreateLicenseDto licenseDto);
        Task DeleteLicenseAsync(int licenseId);
        Task<List<GetLicenseDto>> GetAllLicensesAsync();
        Task<GetLicenseDto> GetLicenseByIdAsync(int licenseId);
        Task UpdateLicenseAsync(int licenseId, UpdateLicenseDto licenseDto);
    }
}
