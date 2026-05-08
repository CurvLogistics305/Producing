using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Tracking;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset;

namespace ProducingAPI.Core.Services.Entities.Implementations.Asset
{
    public class TrackingService(ITrackingRepository trackingRepository) : ITrackingService
    {
        private readonly ITrackingRepository _trackingRepository = trackingRepository;

        public async Task<GetTrackingDto> GetTrackingByIdAsync(int trackingId)
        {
            var tracking = await _trackingRepository.GetByIdAsync(trackingId);

            return tracking == null
                ? throw new Exception("Tracking not found")
                : new GetTrackingDto
                {
                    TrackingId = tracking.TrackingId,
                    Description = tracking.Description,
                    Source = tracking.Source,
                    Frequency = tracking.Frequency,
                    IsTracking = tracking.IsTracking,
                    IsTrackable = tracking.IsTrackable,
                    DeltaDistance = tracking.DeltaDistance,
                    DeltaTime = tracking.DeltaTime,
                    CreatedOn = tracking.CreatedOn,
                    DeviceCreatedOn = tracking.DeviceCreatedOn,
                    AddressId = tracking.AddressId,
                    RouteStepId = tracking.RouteStepId,
                    LastEtaDetailId = tracking.LastEtaDetailId
                };
        }

        public async Task<List<GetTrackingDto>> GetAllTrackingsAsync()
        {
            var trackings = await _trackingRepository.GetAllAsync();

            return trackings.Select(t => new GetTrackingDto
            {
                TrackingId = t.TrackingId,
                Description = t.Description,
                Source = t.Source,
                Frequency = t.Frequency,
                IsTracking = t.IsTracking,
                IsTrackable = t.IsTrackable,
                DeltaDistance = t.DeltaDistance,
                DeltaTime = t.DeltaTime,
                CreatedOn = t.CreatedOn,
                DeviceCreatedOn = t.DeviceCreatedOn,
                AddressId = t.AddressId,
                RouteStepId = t.RouteStepId,
                LastEtaDetailId = t.LastEtaDetailId
            }).ToList();
        }

        public async Task<int> CreateTrackingAsync(CreateTrackingDto trackingDto)
        {
            var tracking = new Tracking
            {
                Description = trackingDto.Description,
                Source = trackingDto.Source,
                Frequency = trackingDto.Frequency,
                IsTracking = trackingDto.IsTracking,
                IsTrackable = trackingDto.IsTrackable,
                DeltaDistance = trackingDto.DeltaDistance,
                DeltaTime = trackingDto.DeltaTime,
                DeviceCreatedOn = trackingDto.DeviceCreatedOn,
                CreatedOn = DateTime.UtcNow,
                AddressId = trackingDto.AddressId,
                RouteStepId = trackingDto.RouteStepId,
                LastEtaDetailId = trackingDto.LastEtaDetailId
            };

            await _trackingRepository.AddAsync(tracking);

            return tracking.TrackingId;
        }

        public async Task UpdateTrackingAsync(int trackingId, UpdateTrackingDto trackingDto)
        {
            var tracking = await _trackingRepository.GetByIdAsync(trackingId) ??
                throw new Exception("Tracking not found");

            tracking.Description = trackingDto.Description;
            tracking.Source = trackingDto.Source;
            tracking.Frequency = trackingDto.Frequency;
            tracking.IsTracking = trackingDto.IsTracking;
            tracking.IsTrackable = trackingDto.IsTrackable;
            tracking.DeltaDistance = trackingDto.DeltaDistance;
            tracking.DeltaTime = trackingDto.DeltaTime;
            tracking.AddressId = trackingDto.AddressId;
            tracking.RouteStepId = trackingDto.RouteStepId;
            tracking.LastEtaDetailId = trackingDto.LastEtaDetailId;

            await _trackingRepository.UpdateAsync(tracking);
        }

        public async Task DeleteTrackingAsync(int trackingId)
        {
            await _trackingRepository.DeleteAsync(trackingId);
        }
    }
}
