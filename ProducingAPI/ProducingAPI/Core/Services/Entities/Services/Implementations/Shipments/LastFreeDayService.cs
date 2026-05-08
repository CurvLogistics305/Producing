using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.LastFreeDay;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class LastFreeDayService(ILastFreeDayRepository lastFreeDayRepository) : ILastFreeDayService
    {
        private readonly ILastFreeDayRepository _lastFreeDayRepository = lastFreeDayRepository;

        public async Task<GetLastFreeDayDto> GetLastFreeDayByIdAsync(int lastFreeDayId)
        {
            var lastFreeDay = await _lastFreeDayRepository.GetByIdAsync(lastFreeDayId);

            return lastFreeDay == null
                ? throw new Exception("LastFreeDay not found")
                : new GetLastFreeDayDto
                {
                    LastFreeDayId = lastFreeDay.LastFreeDayId,
                    Date = lastFreeDay.Date,
                    TimeZone = lastFreeDay.TimeZone,
                    HasTime = lastFreeDay.HasTime
                };
        }

        public async Task<List<GetLastFreeDayDto>> GetAllLastFreeDaysAsync()
        {
            var lastFreeDays = await _lastFreeDayRepository.GetAllAsync();

            return [.. lastFreeDays.Select(lfd => new GetLastFreeDayDto
            {
                LastFreeDayId = lfd.LastFreeDayId,
                Date = lfd.Date,
                TimeZone = lfd.TimeZone,
                HasTime = lfd.HasTime
            })];
        }

        public async Task<int> CreateLastFreeDayAsync(CreateLastFreeDayDto lastFreeDayDto)
        {
            var lastFreeDay = new LastFreeDay
            {
                Date = lastFreeDayDto.Date,
                TimeZone = lastFreeDayDto.TimeZone,
                HasTime = lastFreeDayDto.HasTime
            };

            await _lastFreeDayRepository.AddAsync(lastFreeDay);

            return lastFreeDay.LastFreeDayId;
        }

        public async Task UpdateLastFreeDayAsync(int lastFreeDayId, UpdateLastFreeDayDto lastFreeDayDto)
        {
            var lastFreeDay = await _lastFreeDayRepository.GetByIdAsync(lastFreeDayId) ??
                throw new Exception("LastFreeDay not found");

            lastFreeDay.Date = lastFreeDayDto.Date;
            lastFreeDay.TimeZone = lastFreeDayDto.TimeZone;
            lastFreeDay.HasTime = lastFreeDayDto.HasTime;

            await _lastFreeDayRepository.UpdateAsync(lastFreeDay);
        }

        public async Task DeleteLastFreeDayAsync(int lastFreeDayId)
        {
            await _lastFreeDayRepository.DeleteAsync(lastFreeDayId);
        }
    }
}
