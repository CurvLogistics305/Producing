using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.SCAC;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Carriers
{
    public interface ISCACService
    {
        Task<string> CreateScacAsync(CreateScacDto scacDto);
        Task DeleteScacAsync(string scacId);
        Task<List<GetScacDto>> GetAllScacsAsync();
        Task<GetScacDto> GetScacByIdAsync(string scacId);
        Task UpdateScacAsync(string scacId, UpdateScacDto scacDto);
    }
}
