using ProducingAPI.Core.Domain.DTOs.Entities.Vendor;
using ProducingAPI.Core.Domain.Entities.BusinessEntity;
using ProducingAPI.Core.Services.Entities.Interfaces;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities;

namespace ProducingAPI.Core.Services.Entities.Implementations
{
    public class VendorService(IVendorRepository vendorRepository, IContactInfoService contactInfoService) : IVendorService
    {
        private readonly IVendorRepository _vendorRepository = vendorRepository;
        private readonly IContactInfoService _contactInfoService = contactInfoService;

        public async Task<GetVendorDto> GetVendorByIdAsync(int vendorId)
        {
            var vendor = await _vendorRepository.GetByIdAsync(vendorId) ?? throw new Exception("Vendor not found");

            return new GetVendorDto
            {
                VendorId = vendor.VendorId,
                Name = vendor.Name,
                ContactInfoId = vendor.ContactInfoId
            };
        }

        public async Task<List<GetVendorDto>> GetAllVendorsAsync()
        {
            var vendors = await _vendorRepository.GetAllAsync();
            return [.. vendors.Select(v => new GetVendorDto
            {
                VendorId = v.VendorId,
                Name = v.Name,
                ContactInfoId = v.ContactInfoId
            })];
        }

        public async Task<int> CreateVendorAsync(CreateVendorDto vendorDto)
        {
            _ = await _contactInfoService.GetContactInfoByIdAsync(vendorDto.ContactInfoId) ??
                throw new Exception("ContactInfo not found");

            var vendor = new Vendor
            {
                Name = vendorDto.Name,
                ContactInfoId = vendorDto.ContactInfoId
            };

            await _vendorRepository.AddAsync(vendor);

            return vendor.VendorId;
        }

        public async Task UpdateVendorAsync(int vendorId, UpdateVendorDto vendorDto)
        {
            var vendor = await _vendorRepository.GetByIdAsync(vendorId) ?? throw new Exception("Vendor not found");

            _ = await _contactInfoService.GetContactInfoByIdAsync(vendorDto.ContactInfoId) ??
                throw new Exception("ContactInfo not found");

            vendor.Name = vendorDto.Name;
            vendor.ContactInfoId = vendorDto.ContactInfoId;

            await _vendorRepository.UpdateAsync(vendor);
        }

        public async Task DeleteVendorAsync(int vendorId)
        {
            await _vendorRepository.DeleteAsync(vendorId);
        }
    }
}
