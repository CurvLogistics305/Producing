using ProducingAPI.Core.Domain.DTOs.Entities.Incidents;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Incidents
{
    public interface IIncidentService
    {
        Task<List<GetIncidentDto>> GetAllIncidentsAsync();
        Task<GetIncidentDto> GetIncidentByIdAsync(int incidentId);
        Task<int> CreateIncidentAsync(CreateIncidentDto incidentDto);
        Task UpdateIncidentAsync(int incidentId, UpdateIncidentDto incidentDto);
        Task DeleteIncidentAsync(int incidentId);
    }
}
