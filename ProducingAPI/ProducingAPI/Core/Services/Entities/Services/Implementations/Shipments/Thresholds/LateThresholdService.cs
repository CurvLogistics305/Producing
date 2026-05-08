using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Thresholds.LateThreshold;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Thresholds;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Thresholds;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Thresholds;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Thresholds
{
    public class LateThresholdService : ILateThresholdService
    {
        private readonly ILateThresholdRepository _lateThresholdRepository;
        private readonly IThresholdService _thresholdService;

        public LateThresholdService(
            ILateThresholdRepository lateThresholdRepository,
            IThresholdService thresholdService)
        {
            _lateThresholdRepository = lateThresholdRepository;
            _thresholdService = thresholdService;
        }

        public async Task<GetLateThresholdDto> GetLateThresholdByIdAsync(int lateThresholdId)
        {
            var lateThreshold = await _lateThresholdRepository.GetByIdAsync(lateThresholdId);

            return lateThreshold == null
                ? throw new Exception("LateThreshold not found")
                : new GetLateThresholdDto
                {
                    LateThresholdId = lateThreshold.LateThresholdId,
                    ApproachingThresholdId = lateThreshold.ApproachingThresholdId,
                    //Approaching = new GetThresholdDto
                    //{
                    //    ThresholdId = lateThreshold.Approaching.ThresholdId,
                    //    Value = lateThreshold.Approaching.Value
                    //// map remaining fields
                    //},
                    RunningThresholdId = lateThreshold.RunningThresholdId,
                    //Running = new GetThresholdDto
                    //{
                    //    ThresholdId = lateThreshold.Running.ThresholdId,
                    //    Value = lateThreshold.Running.Value
                    // map remaining fields
                    //}
                };
        }

        public async Task<List<GetLateThresholdDto>> GetAllLateThresholdsAsync()
        {
            var lateThresholds = await _lateThresholdRepository.GetAllAsync();

            return lateThresholds.Select(lt => new GetLateThresholdDto
            {
                LateThresholdId = lt.LateThresholdId,
                ApproachingThresholdId = lt.ApproachingThresholdId,
                //Approaching = new GetThresholdDto
                //{
                //    ThresholdId = lt.Approaching.ThresholdId,
                //    Value = lt.Approaching.Value
                //    // map remaining fields
                //},
                RunningThresholdId = lt.RunningThresholdId,
                //Running = new GetThresholdDto
                //{
                //    ThresholdId = lt.Running.ThresholdId,
                //    Value = lt.Running.Value
                //    // map remaining fields
                //}
            }).ToList();
        }

        public async Task<int> CreateLateThresholdAsync(CreateLateThresholdDto lateThresholdDto)
        {
            var approaching = await _thresholdService.GetThresholdByIdAsync(lateThresholdDto.ApproachingThresholdId);
            var running = await _thresholdService.GetThresholdByIdAsync(lateThresholdDto.RunningThresholdId);

            if (approaching == null || running == null)
                throw new Exception("Threshold not found");

            var lateThreshold = new LateThreshold
            {
                ApproachingThresholdId = lateThresholdDto.ApproachingThresholdId,
                RunningThresholdId = lateThresholdDto.RunningThresholdId
            };

            await _lateThresholdRepository.AddAsync(lateThreshold);

            return lateThreshold.LateThresholdId;
        }

        public async Task UpdateLateThresholdAsync(int lateThresholdId, UpdateLateThresholdDto lateThresholdDto)
        {
            var lateThreshold = await _lateThresholdRepository.GetByIdAsync(lateThresholdId) ??
                throw new Exception("LateThreshold not found");

            var approaching = await _thresholdService.GetThresholdByIdAsync(lateThresholdDto.ApproachingThresholdId);
            var running = await _thresholdService.GetThresholdByIdAsync(lateThresholdDto.RunningThresholdId);

            if (approaching == null || running == null)
                throw new Exception("Threshold not found");

            lateThreshold.ApproachingThresholdId = lateThresholdDto.ApproachingThresholdId;
            lateThreshold.RunningThresholdId = lateThresholdDto.RunningThresholdId;

            await _lateThresholdRepository.UpdateAsync(lateThreshold);
        }

        public async Task DeleteLateThresholdAsync(int lateThresholdId)
        {
            await _lateThresholdRepository.DeleteAsync(lateThresholdId);
        }
    }
}
