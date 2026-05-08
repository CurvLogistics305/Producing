using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.SteamShipLine;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class SteamShipLineService(ISteamShipLineRepository steamShipLineRepository) : ISteamShipLineService
    {
        private readonly ISteamShipLineRepository _steamShipLineRepository = steamShipLineRepository;

        public async Task<GetSteamShipLineDto> GetSteamShipLineByIdAsync(int steamShipLineId)
        {
            var steamShipLine = await _steamShipLineRepository.GetByIdAsync(steamShipLineId);

            return steamShipLine == null
                ? throw new Exception("SteamShipLine not found")
                : new GetSteamShipLineDto
                {
                    SteamShipLineId = steamShipLine.SteamShipLineId,
                    Scac = steamShipLine.Scac,
                    Name = steamShipLine.Name
                };
        }

        public async Task<List<GetSteamShipLineDto>> GetAllSteamShipLinesAsync()
        {
            var steamShipLines = await _steamShipLineRepository.GetAllAsync();

            return steamShipLines.Select(ss => new GetSteamShipLineDto
            {
                SteamShipLineId = ss.SteamShipLineId,
                Scac = ss.Scac,
                Name = ss.Name
            }).ToList();
        }

        public async Task<int> CreateSteamShipLineAsync(CreateSteamShipLineDto steamShipLineDto)
        {
            var steamShipLine = new SteamShipLine
            {
                Scac = steamShipLineDto.Scac,
                Name = steamShipLineDto.Name
            };

            await _steamShipLineRepository.AddAsync(steamShipLine);

            return steamShipLine.SteamShipLineId;
        }

        public async Task UpdateSteamShipLineAsync(int steamShipLineId, UpdateSteamShipLineDto steamShipLineDto)
        {
            var steamShipLine = await _steamShipLineRepository.GetByIdAsync(steamShipLineId) ??
                throw new Exception("SteamShipLine not found");

            steamShipLine.Scac = steamShipLineDto.Scac;
            steamShipLine.Name = steamShipLineDto.Name;

            await _steamShipLineRepository.UpdateAsync(steamShipLine);
        }

        public async Task DeleteSteamShipLineAsync(int steamShipLineId)
        {
            await _steamShipLineRepository.DeleteAsync(steamShipLineId);
        }
    }
}
