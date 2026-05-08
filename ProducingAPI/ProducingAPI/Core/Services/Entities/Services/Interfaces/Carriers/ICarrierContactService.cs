using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierContact;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Carriers
{
    public interface ICarrierContactService
    {
        Task<List<GetCarrierContactDto>> GetCarrierContactsByCarrierIdAsync(int carrierId);
        Task<GetCarrierContactDto> GetCarrierContactByIdAsync(int id);
        Task<int> CreateCarrierContactAsync(CreateCarrierContactDto dto);
        Task UpdateCarrierContactAsync(int id, UpdateCarrierContactDto dto);
        Task DeleteCarrierContactAsync(int id);
    }
}
