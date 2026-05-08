using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.LastEtaDetail;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class LastEtaDetailService(ILastEtaDetailRepository lastEtaDetailRepository, IGPSService gpsService) : ILastEtaDetailService
    {
        private readonly ILastEtaDetailRepository _lastEtaDetailRepository = lastEtaDetailRepository;
        private readonly IGPSService _gpsService = gpsService;

        public async Task<GetLastEtaDetailDto> GetLastEtaDetailByIdAsync(int lastEtaDetailId)
        {

            var lastEtaDetail = await _lastEtaDetailRepository.GetByIdAsync(lastEtaDetailId);
            return lastEtaDetail == null
                ? throw new Exception("LastEtaDetail not found")
                : new GetLastEtaDetailDto
                {
                    LastEtaDetailId = lastEtaDetail.LastEtaDetailId,
                    GpsId = lastEtaDetail.GpsId
                };
        }

        public async Task<List<GetLastEtaDetailDto>> GetAllLastEtaDetailsAsync()
        {
            var lastEtaDetails = await _lastEtaDetailRepository.GetAllAsync();

            return lastEtaDetails.Select(letd => new GetLastEtaDetailDto
            {
                LastEtaDetailId = letd.LastEtaDetailId,
                GpsId = letd.GpsId
            }).ToList();
        }

        public async Task<int> CreateLastEtaDetailAsync(CreateLastEtaDetailDto lastEtaDetailDto)
        {
            var gps = await _gpsService.GetGpsByIdAsync(lastEtaDetailDto.GpsId) ??
                throw new Exception("Gps entity not found");

            var lastEtaDetail = new LastEtaDetail
            {
                GpsId = lastEtaDetailDto.GpsId
            };

            await _lastEtaDetailRepository.AddAsync(lastEtaDetail);

            return lastEtaDetail.LastEtaDetailId;
        }

        public async Task UpdateLastEtaDetailAsync(int lastEtaDetailId, UpdateLastEtaDetailDto lastEtaDetailDto)
        {
            var lastEtaDetail = await _lastEtaDetailRepository.GetByIdAsync(lastEtaDetailId) ??
                throw new Exception("LastEtaDetail not found");

            var gps = await _gpsService.GetGpsByIdAsync(lastEtaDetailDto.GpsId) ??
                throw new Exception("Gps entity not found");

            lastEtaDetail.GpsId = lastEtaDetailDto.GpsId;

            await _lastEtaDetailRepository.UpdateAsync(lastEtaDetail);
        }

        public async Task DeleteLastEtaDetailAsync(int lastEtaDetailId)
        {
            await _lastEtaDetailRepository.DeleteAsync(lastEtaDetailId);
        }
    }
}
