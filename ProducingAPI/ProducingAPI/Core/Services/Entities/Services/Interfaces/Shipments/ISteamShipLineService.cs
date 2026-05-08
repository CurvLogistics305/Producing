using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.SteamShipLine;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface ISteamShipLineService
    {
        Task<int> CreateSteamShipLineAsync(CreateSteamShipLineDto steamShipLineDto);
        Task DeleteSteamShipLineAsync(int steamShipLineId);
        Task<List<GetSteamShipLineDto>> GetAllSteamShipLinesAsync();
        Task<GetSteamShipLineDto> GetSteamShipLineByIdAsync(int steamShipLineId);
        Task UpdateSteamShipLineAsync(int steamShipLineId, UpdateSteamShipLineDto steamShipLineDto);
    }
}
