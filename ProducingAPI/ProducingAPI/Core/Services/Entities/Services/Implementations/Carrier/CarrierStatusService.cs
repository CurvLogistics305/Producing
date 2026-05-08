using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierStatus;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Services.Entities.Interfaces.Carriers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Carriers;

namespace ProducingAPI.Core.Services.Entities.Implementations.Carrier
{
    public class CarrierStatusService(ICarrierStatusRepository carrierStatusRepository) : ICarrierStatusService
    {
        private readonly ICarrierStatusRepository _carrierStatusRepository = carrierStatusRepository;

        public async Task<GetCarrierStatusDto> GetCarrierStatusByIdAsync(int carrierStatusId)
        {
            var carrierStatus = await _carrierStatusRepository.GetByIdAsync(carrierStatusId)
                ?? throw new Exception("CarrierStatus not found");

            return new GetCarrierStatusDto
            {
                CarrierStatusId = carrierStatus.CarrierStatusId,
                StatusName = carrierStatus.StatusName,
                Notes = carrierStatus.Notes
            };
        }

        public async Task<List<GetCarrierStatusDto>> GetAllCarrierStatusesAsync()
        {
            var carrierStatuses = await _carrierStatusRepository.GetAllAsync();

            return [.. carrierStatuses.Select(cs => new GetCarrierStatusDto
            {
                CarrierStatusId = cs.CarrierStatusId,
                StatusName = cs.StatusName,
                Notes = cs.Notes
            })];
        }

        public async Task<int> CreateCarrierStatusAsync(CreateCarrierStatusDto carrierStatusDto)
        {
            var carrierStatus = new CarrierStatus
            {
                StatusName = carrierStatusDto.StatusName,
                Notes = carrierStatusDto.Notes
            };

            await _carrierStatusRepository.AddAsync(carrierStatus);

            return carrierStatus.CarrierStatusId;
        }

        public async Task UpdateCarrierStatusAsync(int carrierStatusId, UpdateCarrierStatusDto carrierStatusDto)
        {
            var carrierStatus = await _carrierStatusRepository.GetByIdAsync(carrierStatusId) ??
                throw new Exception("CarrierStatus not found");

            carrierStatus.StatusName = carrierStatusDto.StatusName;
            carrierStatus.Notes = carrierStatusDto.Notes;

            await _carrierStatusRepository.UpdateAsync(carrierStatus);
        }

        public async Task DeleteCarrierStatusAsync(int carrierStatusId)
        {
            await _carrierStatusRepository.DeleteAsync(carrierStatusId);
        }
    }
}
