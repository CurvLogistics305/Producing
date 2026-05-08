using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps.PickUpDates;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.PickUps;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.PickUps;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.PickUps
{
    public class PickUpDateService(IPickUpDateRepository pickUpDateRepository, IPickUpService pickUpService) : IPickUpDateService
    {
        private readonly IPickUpDateRepository _pickUpDateRepository = pickUpDateRepository;
        private readonly IPickUpService _pickUpService = pickUpService;

        public async Task<GetPickUpDateDto> GetPickUpDateByIdAsync(int pickUpDateId)
        {
            var pickUpDate = await _pickUpDateRepository.GetByIdAsync(pickUpDateId);

            return pickUpDate == null
                ? throw new Exception("PickUpDate not found")
                : new GetPickUpDateDto
                {
                    PickUpDateId = pickUpDate.PickUpDateId,
                    Date = pickUpDate.Date,
                    TimeZone = pickUpDate.TimeZone,
                    HasTime = pickUpDate.HasTime,
                    PickUpId = pickUpDate.PickUpId
                    //PickUp = new GetPickUpDto
                    //{
                    //    PickUpId = pickUpDate.PickUp.PickUpId,
                    //    Location = pickUpDate.PickUp.Location,
                    //    PlannedDateTime = pickUpDate.PickUp.PlannedDateTime,
                    //    ActualArrival = pickUpDate.PickUp.ActualArrival
                    //}
                };
        }

        public async Task<List<GetPickUpDateDto>> GetAllPickUpDatesAsync()
        {
            var pickUpDates = await _pickUpDateRepository.GetAllAsync();

            return pickUpDates.Select(pd => new GetPickUpDateDto
            {
                PickUpDateId = pd.PickUpDateId,
                Date = pd.Date,
                TimeZone = pd.TimeZone,
                HasTime = pd.HasTime,
                PickUpId = pd.PickUpId
                //PickUp = new GetPickUpDto
                //{
                //    PickUpId = pd.PickUp.PickUpId,
                //    Location = pd.PickUp.Location,
                //    PlannedDateTime = pd.PickUp.PlannedDateTime,
                //    ActualArrival = pd.PickUp.ActualArrival
                //}
            }).ToList();
        }

        public async Task<int> CreatePickUpDateAsync(CreatePickUpDateDto pickUpDateDto)
        {
            _ = await _pickUpService.GetPickUpByIdAsync(pickUpDateDto.PickUpId) ??
                throw new Exception("PickUp not found");

            var pickUpDate = new PickUpDate
            {
                Date = pickUpDateDto.Date,
                TimeZone = pickUpDateDto.TimeZone,
                HasTime = pickUpDateDto.HasTime,
                PickUpId = pickUpDateDto.PickUpId
            };

            await _pickUpDateRepository.AddAsync(pickUpDate);

            return pickUpDate.PickUpDateId;
        }

        public async Task UpdatePickUpDateAsync(int pickUpDateId, UpdatePickUpDateDto pickUpDateDto)
        {
            var pickUpDate = await _pickUpDateRepository.GetByIdAsync(pickUpDateId) ??
                throw new Exception("PickUpDate not found");
            _ = await _pickUpService.GetPickUpByIdAsync(pickUpDateDto.PickUpId) ??
                throw new Exception("PickUp not found");

            pickUpDate.Date = pickUpDateDto.Date;
            pickUpDate.TimeZone = pickUpDateDto.TimeZone;
            pickUpDate.HasTime = pickUpDateDto.HasTime;
            pickUpDate.PickUpId = pickUpDateDto.PickUpId;

            await _pickUpDateRepository.UpdateAsync(pickUpDate);
        }

        public async Task DeletePickUpDateAsync(int pickUpDateId)
        {
            await _pickUpDateRepository.DeleteAsync(pickUpDateId);
        }
    }
}
