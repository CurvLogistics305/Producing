using ProducingAPI.Core.Domain.DTOs.Entities.Incidents.IncidentDocument;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Incidents
{
    public interface IIncidentDocumentService
    {
        Task<List<GetIncidentDocumentDto>> GetAllIncidentDocumentsAsync();
        Task<GetIncidentDocumentDto> GetIncidentDocumentByIdAsync(int incidentDocumentId);
        Task<int> CreateIncidentDocumentAsync(CreateIncidentDocumentDto incidentDocumentDto);
        Task UpdateIncidentDocumentAsync(int incidentDocumentId, UpdateIncidentDocumentDto incidentDocumentDto);
        Task DeleteIncidentDocumentAsync(int incidentDocumentId);
    }
}
