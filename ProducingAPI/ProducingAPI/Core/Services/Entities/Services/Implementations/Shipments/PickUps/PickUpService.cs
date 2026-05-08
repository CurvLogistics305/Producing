using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.PickUps;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.PickUps;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Shipments.PickUps
{
    public class PickUpService(IPickUpRepository pickUpRepository) : IPickUpService
    {
        private readonly IPickUpRepository _pickUpRepository = pickUpRepository;

        public async Task<GetPickUpDto> GetPickUpByIdAsync(int pickUpId)
        {
            var pickUp = await _pickUpRepository.GetByIdAsync(pickUpId);

            return pickUp == null
                ? throw new Exception("PickUp not found")
                : new GetPickUpDto
                {
                    PickUpId = pickUp.PickUpId,
                    LocationId = pickUp.LocationId,
                    PlannedDateTime = pickUp.PlannedDateTime,
                    ActualArrival = pickUp.ActualArrival
                };
        }

        public async Task<List<GetPickUpDto>> GetAllPickUpsAsync()
        {
            var pickUps = await _pickUpRepository.GetAllAsync();

            return [.. pickUps.Select(p => new GetPickUpDto
            {
                PickUpId = p.PickUpId,
                LocationId = p.LocationId,
                PlannedDateTime = p.PlannedDateTime,
                ActualArrival = p.ActualArrival
            })];
        }

        public async Task<int> CreatePickUpAsync(CreatePickUpDto pickUpDto)
        {
            var pickUp = new PickUp
            {
                LocationId = pickUpDto.LocationId,
                PlannedDateTime = pickUpDto.PlannedDateTime,
                ActualArrival = pickUpDto.ActualArrival
            };

            await _pickUpRepository.AddAsync(pickUp);

            return pickUp.PickUpId;
        }

        public async Task UpdatePickUpAsync(int pickUpId, UpdatePickUpDto pickUpDto)
        {
            var pickUp = await _pickUpRepository.GetByIdAsync(pickUpId) ??
                throw new Exception("PickUp not found");

            pickUp.LocationId = pickUpDto.LocationId;
            pickUp.PlannedDateTime = pickUpDto.PlannedDateTime;
            pickUp.ActualArrival = pickUpDto.ActualArrival;

            await _pickUpRepository.UpdateAsync(pickUp);
        }

        public async Task DeletePickUpAsync(int pickUpId)
        {
            await _pickUpRepository.DeleteAsync(pickUpId);
        }
    }
}
