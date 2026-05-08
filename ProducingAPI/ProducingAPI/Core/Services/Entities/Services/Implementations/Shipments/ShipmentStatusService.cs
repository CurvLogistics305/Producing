using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ShipmentStatus;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class ShipmentStatusService(IShipmentStatusRepository shipmentStatusRepository, IRunningLateService runningLateService) : IShipmentStatusService
    {
        private readonly IShipmentStatusRepository _shipmentStatusRepository = shipmentStatusRepository;
        private readonly IRunningLateService _runningLateService = runningLateService;

        public async Task<GetShipmentStatusDto> GetShipmentStatusByIdAsync(int shipmentStatusId)
        {
            var shipmentStatus = await _shipmentStatusRepository.GetByIdAsync(shipmentStatusId);

            return shipmentStatus == null
                ? throw new Exception("ShipmentStatus not found")
                : new GetShipmentStatusDto
                {
                    ShipmentStatusId = shipmentStatus.ShipmentStatusId,
                    StatusCode = shipmentStatus.StatusCode,
                    Notes = shipmentStatus.Notes,
                    Description = shipmentStatus.Description,
                    Category = shipmentStatus.Category,
                    NextLocationType = shipmentStatus.NextLocationType,
                    GlobalLocationId = shipmentStatus.GlobalLocationId,
                    RunningLateId = shipmentStatus.RunningLateId,
                    LocationIds = [.. shipmentStatus.Locations.Select(l => l.LocationId)],
                    ShipmentDateIds = [.. shipmentStatus.ShipmentStartDates.Select(sd => sd.ShipmentStartDateId)]
                };
        }

        public async Task<List<GetShipmentStatusDto>> GetAllShipmentStatusesAsync()
        {
            var shipmentStatuses = await _shipmentStatusRepository.GetAllAsync();

            return [.. shipmentStatuses.Select(ss => new GetShipmentStatusDto
            {
                ShipmentStatusId = ss.ShipmentStatusId,
                StatusCode = ss.StatusCode,
                Notes = ss.Notes,
                Description = ss.Description,
                Category = ss.Category,
                NextLocationType = ss.NextLocationType,
                GlobalLocationId = ss.GlobalLocationId,
                RunningLateId = ss.RunningLateId,
                LocationIds = [.. ss.Locations.Select(l => l.LocationId)],
                ShipmentDateIds = [.. ss.ShipmentStartDates.Select(sd => sd.ShipmentStartDateId)]
            })];
        }

        public async Task<int> CreateShipmentStatusAsync(CreateShipmentStatusDto shipmentStatusDto)
        {
            var runningLate = await _runningLateService.GetRunningLateByIdAsync(shipmentStatusDto.RunningLateId) ??
                throw new Exception("RunningLate entity not found");

            var shipmentStatus = new ShipmentStatus
            {
                StatusCode = shipmentStatusDto.StatusCode,
                Notes = shipmentStatusDto.Notes,
                Description = shipmentStatusDto.Description,
                Category = shipmentStatusDto.Category,
                NextLocationType = shipmentStatusDto.NextLocationType,
                GlobalLocationId = shipmentStatusDto.GlobalLocationId,
                RunningLateId = shipmentStatusDto.RunningLateId
            };

            await _shipmentStatusRepository.AddAsync(shipmentStatus);

            return shipmentStatus.ShipmentStatusId;
        }

        public async Task UpdateShipmentStatusAsync(int shipmentStatusId, UpdateShipmentStatusDto shipmentStatusDto)
        {
            var shipmentStatus = await _shipmentStatusRepository.GetByIdAsync(shipmentStatusId) ??
                throw new Exception("ShipmentStatus not found");

            var runningLate = await _runningLateService.GetRunningLateByIdAsync(shipmentStatusDto.RunningLateId) ??
                throw new Exception("RunningLate entity not found");

            shipmentStatus.StatusCode = shipmentStatusDto.StatusCode;
            shipmentStatus.Notes = shipmentStatusDto.Notes;
            shipmentStatus.Description = shipmentStatusDto.Description;
            shipmentStatus.Category = shipmentStatusDto.Category;
            shipmentStatus.NextLocationType = shipmentStatusDto.NextLocationType;
            shipmentStatus.GlobalLocationId = shipmentStatusDto.GlobalLocationId;
            shipmentStatus.RunningLateId = shipmentStatusDto.RunningLateId;

            await _shipmentStatusRepository.UpdateAsync(shipmentStatus);
        }

        public async Task DeleteShipmentStatusAsync(int shipmentStatusId)
        {
            await _shipmentStatusRepository.DeleteAsync(shipmentStatusId);
        }
    }
}
