using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Times.ExpectedDwellTime;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Times;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Times;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Times;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Times
{
    public class ExpectedDwellTimeService(IExpectedDwellTimeRepository expectedDwellTimeRepository) : IExpectedDwellTimeService
    {
        private readonly IExpectedDwellTimeRepository _expectedDwellTimeRepository = expectedDwellTimeRepository;

        public async Task<GetExpectedDwellTimeDto> GetExpectedDwellTimeByIdAsync(int expectedDwellTimeId)
        {
            var expectedDwellTime = await _expectedDwellTimeRepository.GetByIdAsync(expectedDwellTimeId);

            return expectedDwellTime == null
                ? throw new Exception("ExpectedDwellTime not found")
                : new GetExpectedDwellTimeDto
                {
                    ExpectedDwellTimeId = expectedDwellTime.ExpectedDwellTimeId,
                    Value = expectedDwellTime.Value,
                    Units = expectedDwellTime.Units
                };
        }

        public async Task<List<GetExpectedDwellTimeDto>> GetAllExpectedDwellTimesAsync()
        {
            var expectedDwellTimes = await _expectedDwellTimeRepository.GetAllAsync();

            return expectedDwellTimes.Select(edt => new GetExpectedDwellTimeDto
            {
                ExpectedDwellTimeId = edt.ExpectedDwellTimeId,
                Value = edt.Value,
                Units = edt.Units
            }).ToList();
        }

        public async Task<int> CreateExpectedDwellTimeAsync(CreateExpectedDwellTimeDto expectedDwellTimeDto)
        {
            var expectedDwellTime = new ExpectedDwellTime
            {
                Value = expectedDwellTimeDto.Value,
                Units = expectedDwellTimeDto.Units
            };

            await _expectedDwellTimeRepository.AddAsync(expectedDwellTime);

            return expectedDwellTime.ExpectedDwellTimeId;
        }

        public async Task UpdateExpectedDwellTimeAsync(int expectedDwellTimeId, UpdateExpectedDwellTimeDto expectedDwellTimeDto)
        {
            var expectedDwellTime = await _expectedDwellTimeRepository.GetByIdAsync(expectedDwellTimeId) ??
                throw new Exception("ExpectedDwellTime not found");

            expectedDwellTime.Value = expectedDwellTimeDto.Value;
            expectedDwellTime.Units = expectedDwellTimeDto.Units;

            await _expectedDwellTimeRepository.UpdateAsync(expectedDwellTime);
        }

        public async Task DeleteExpectedDwellTimeAsync(int expectedDwellTimeId)
        {
            await _expectedDwellTimeRepository.DeleteAsync(expectedDwellTimeId);
        }
    }
}
