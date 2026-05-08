using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierService;
using ProducingAPI.Core.Services.Entities.Interfaces.Carriers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Carriers;

namespace ProducingAPI.Core.Services.Entities.Implementations.Carrier
{
    public class CarrierServiceService(ICarrierServiceRepository carrierServiceRepository) : ICarrierServiceService
    {
        private readonly ICarrierServiceRepository _carrierServiceRepository = carrierServiceRepository;

        public async Task<GetCarrierServiceDto> GetCarrierServiceByIdAsync(string serviceId)
        {
            var carrierService = await _carrierServiceRepository.GetByIdAsync(serviceId);

            return new GetCarrierServiceDto
            {
                ServiceId = carrierService.ServiceId,
                ServiceCode = carrierService.ServiceCode,
                Deleted = carrierService.Deleted
            };
        }

        public async Task<List<GetCarrierServiceDto>> GetAllCarrierServicesAsync()
        {
            var carrierServices = await _carrierServiceRepository.GetAllAsync();

            return carrierServices.Select(cs => new GetCarrierServiceDto
            {
                ServiceId = cs.ServiceId,
                ServiceCode = cs.ServiceCode,
                Deleted = cs.Deleted
            }).ToList();
        }

        public async Task<string> CreateCarrierServiceAsync(CreateCarrierServiceDto carrierServiceDto)
        {
            var carrierService = new ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers.CarrierService
            {
                ServiceId = Guid.NewGuid().ToString(),  // Generating a unique ID for ServiceId
                ServiceCode = carrierServiceDto.ServiceCode
            };

            await _carrierServiceRepository.AddAsync(carrierService);

            return carrierService.ServiceId;
        }

        public async Task UpdateCarrierServiceAsync(string serviceId, UpdateCarrierServiceDto carrierServiceDto)
        {
            var carrierService = await _carrierServiceRepository.GetByIdAsync(serviceId) ??
                throw new Exception("Carrier service not found");

            carrierService.ServiceCode = carrierServiceDto.ServiceCode;
            carrierService.Deleted = carrierServiceDto.Deleted;

            await _carrierServiceRepository.UpdateAsync(carrierService);
        }

        public async Task DeleteCarrierServiceAsync(string serviceId)
        {
            //NOTE: Mos po duhet me kthy Deleted = true;
            await _carrierServiceRepository.DeleteAsync(serviceId);
        }
    }
}
