using ProducingAPI.Core.Domain.DTOs.Entities.Asset.License;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset;

namespace ProducingAPI.Core.Services.Entities.Implementations.Asset
{
    public class LicenseService(ILicenseRepository licenseRepository) : ILicenseService
    {
        private readonly ILicenseRepository _licenseRepository = licenseRepository;

        public async Task<List<GetLicenseDto>> GetAllLicensesAsync()
        {
            var licenses = await _licenseRepository.GetAllAsync();

            return licenses.Select(l => new GetLicenseDto
            {
                LicenseId = l.LicenseId,
                Number = l.Number,
                Country = l.Country,
                State = l.State
            }).ToList();
        }

        public async Task<GetLicenseDto> GetLicenseByIdAsync(int licenseId)
        {
            var license = await _licenseRepository.GetByIdAsync(licenseId) ??
                throw new Exception("License not found");

            return new GetLicenseDto
            {
                LicenseId = license.LicenseId,
                Number = license.Number,
                Country = license.Country,
                State = license.State
            };
        }

        public async Task<int> CreateLicenseAsync(CreateLicenseDto licenseDto)
        {
            var license = new License
            {
                Number = licenseDto.Number,
                Country = licenseDto.Country,
                State = licenseDto.State
            };

            await _licenseRepository.AddAsync(license);

            return license.LicenseId;
        }

        public async Task UpdateLicenseAsync(int licenseId, UpdateLicenseDto licenseDto)
        {
            var license = await _licenseRepository.GetByIdAsync(licenseId) ??
                throw new Exception("License not found");

            license.Number = licenseDto.Number;
            license.Country = licenseDto.Country;
            license.State = licenseDto.State;

            await _licenseRepository.UpdateAsync(license);
        }

        public async Task DeleteLicenseAsync(int licenseId)
        {
            await _licenseRepository.DeleteAsync(licenseId);
        }
    }
}
