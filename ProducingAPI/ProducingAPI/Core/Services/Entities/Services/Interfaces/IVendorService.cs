using ProducingAPI.Core.Domain.DTOs.Entities.Vendor;

namespace ProducingAPI.Core.Services.Entities.Interfaces
{
    public interface IVendorService
    {
        Task<List<GetVendorDto>> GetAllVendorsAsync();
        Task<GetVendorDto> GetVendorByIdAsync(int vendorId);
        Task<int> CreateVendorAsync(CreateVendorDto vendorDto);
        Task UpdateVendorAsync(int vendorId, UpdateVendorDto vendorDto);
        Task DeleteVendorAsync(int vendorId);
    }
}
