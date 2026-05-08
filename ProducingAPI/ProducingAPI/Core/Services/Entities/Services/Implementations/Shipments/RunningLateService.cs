using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.RunningLate;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Thresholds;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class RunningLateService(
            IRunningLateRepository runningLateRepository,
            ILocationService locationService,
            ILateThresholdService lateThresholdService) : IRunningLateService
    {
        private readonly IRunningLateRepository _runningLateRepository = runningLateRepository;
        private readonly ILocationService _locationService = locationService;
        private readonly ILateThresholdService _lateThresholdService = lateThresholdService;

        public async Task<GetRunningLateDto> GetRunningLateByIdAsync(int runningLateId)
        {
            var runningLate = await _runningLateRepository.GetByIdAsync(runningLateId);

            return runningLate == null
                ? throw new Exception("RunningLate not found")
                : new GetRunningLateDto
                {
                    RunningLateId = runningLate.RunningLateId,
                    LateType = runningLate.LateType,
                    LateDuration = runningLate.LateDuration,
                    LateDurationString = runningLate.LateDurationString,
                    LocationId = runningLate.NextLocationId, //a.k.a LocationId
                    NextLocationType = runningLate.NextLocationType,
                    NextLocationEta = runningLate.NextLocationEta,
                    NextLocationTimeZone = runningLate.NextLocationTimeZone,
                    NextLocationName = runningLate.NextLocationName,
                    NextLocationEtaDate = runningLate.NextLocationEtaDate,
                    NextLocationAppointmentDate = runningLate.NextLocationAppointmentDate,
                    NextLocationAppointment = runningLate.NextLocationAppointment,
                    LateThresholdId = runningLate.LateThresholdId,
                    IsApproachingLate = runningLate.IsApproachingLate,
                    StatusKey = runningLate.StatusKey,
                    LastUpdatedOn = runningLate.LastUpdatedOn
                };
        }

        public async Task<List<GetRunningLateDto>> GetAllRunningLatesAsync()
        {
            var runningLates = await _runningLateRepository.GetAllAsync();

            return runningLates.Select(rl => new GetRunningLateDto
            {
                RunningLateId = rl.RunningLateId,
                LateType = rl.LateType,
                LateDuration = rl.LateDuration,
                LateDurationString = rl.LateDurationString,
                LocationId = rl.NextLocationId, //a.k.a LocationId
                NextLocationType = rl.NextLocationType,
                NextLocationEta = rl.NextLocationEta,
                NextLocationTimeZone = rl.NextLocationTimeZone,
                NextLocationName = rl.NextLocationName,
                NextLocationEtaDate = rl.NextLocationEtaDate,
                NextLocationAppointmentDate = rl.NextLocationAppointmentDate,
                NextLocationAppointment = rl.NextLocationAppointment,
                LateThresholdId = rl.LateThresholdId,
                IsApproachingLate = rl.IsApproachingLate,
                StatusKey = rl.StatusKey,
                LastUpdatedOn = rl.LastUpdatedOn
            }).ToList();
        }

        public async Task<int> CreateRunningLateAsync(CreateRunningLateDto runningLateDto)
        {
            var nextLocation = await _locationService.GetLocationByIdAsync(runningLateDto.LocationId);
            var lateThreshold = await _lateThresholdService.GetLateThresholdByIdAsync(runningLateDto.LateThresholdId);

            if (nextLocation == null || lateThreshold == null) throw new Exception("Related entity not found");

            var runningLate = new RunningLate
            {
                LateType = runningLateDto.LateType,
                LateDuration = runningLateDto.LateDuration,
                LateDurationString = runningLateDto.LateDurationString,
                NextLocationId = runningLateDto.LocationId,
                NextLocationType = runningLateDto.NextLocationType,
                NextLocationEta = runningLateDto.NextLocationEta,
                NextLocationTimeZone = runningLateDto.NextLocationTimeZone,
                NextLocationName = runningLateDto.NextLocationName,
                NextLocationEtaDate = runningLateDto.NextLocationEtaDate,
                NextLocationAppointmentDate = runningLateDto.NextLocationAppointmentDate,
                NextLocationAppointment = runningLateDto.NextLocationAppointment,
                LateThresholdId = runningLateDto.LateThresholdId,
                IsApproachingLate = runningLateDto.IsApproachingLate,
                StatusKey = runningLateDto.StatusKey,
                LastUpdatedOn = runningLateDto.LastUpdatedOn
            };

            await _runningLateRepository.AddAsync(runningLate);

            return runningLate.RunningLateId;
        }

        public async Task UpdateRunningLateAsync(int runningLateId, UpdateRunningLateDto runningLateDto)
        {
            var runningLate = await _runningLateRepository.GetByIdAsync(runningLateId) ??
                throw new Exception("RunningLate not found");

            var nextLocation = await _locationService.GetLocationByIdAsync(runningLateDto.LocationId);
            var lateThreshold = await _lateThresholdService.GetLateThresholdByIdAsync(runningLateDto.LateThresholdId);

            if (nextLocation == null || lateThreshold == null) throw new Exception("Related entity not found");

            runningLate.LateType = runningLateDto.LateType;
            runningLate.LateDuration = runningLateDto.LateDuration;
            runningLate.LateDurationString = runningLateDto.LateDurationString;
            runningLate.NextLocationId = runningLateDto.LocationId;
            runningLate.NextLocationType = runningLateDto.NextLocationType;
            runningLate.NextLocationEta = runningLateDto.NextLocationEta;
            runningLate.NextLocationTimeZone = runningLateDto.NextLocationTimeZone;
            runningLate.NextLocationName = runningLateDto.NextLocationName;
            runningLate.NextLocationEtaDate = runningLateDto.NextLocationEtaDate;
            runningLate.NextLocationAppointmentDate = runningLateDto.NextLocationAppointmentDate;
            runningLate.NextLocationAppointment = runningLateDto.NextLocationAppointment;
            runningLate.LateThresholdId = runningLateDto.LateThresholdId;
            runningLate.IsApproachingLate = runningLateDto.IsApproachingLate;
            runningLate.StatusKey = runningLateDto.StatusKey;
            runningLate.LastUpdatedOn = runningLateDto.LastUpdatedOn;

            await _runningLateRepository.UpdateAsync(runningLate);
        }

        public async Task DeleteRunningLateAsync(int runningLateId)
        {
            await _runningLateRepository.DeleteAsync(runningLateId);
        }
    }
}
