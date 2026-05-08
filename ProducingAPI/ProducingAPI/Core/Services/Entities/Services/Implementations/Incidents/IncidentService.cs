using ProducingAPI.Core.Domain.DTOs.Entities.Incidents;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Incidents;
using ProducingAPI.Core.Services.Entities.Interfaces.Incidents;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Incidents;

namespace ProducingAPI.Core.Services.Entities.Implementations.Incidents
{
    public class IncidentService(IIncidentRepository incidentRepository, IIncidentDocumentService incidentDocumentService) : IIncidentService
    {
        private readonly IIncidentRepository _incidentRepository = incidentRepository;
        private readonly IIncidentDocumentService _incidentDocumentService = incidentDocumentService;

        public async Task<GetIncidentDto> GetIncidentByIdAsync(int incidentId)
        {
            var incident = await _incidentRepository.GetByIdAsync(incidentId) ??
                throw new Exception("Incident not found");

            return new GetIncidentDto
            {
                IncidentId = incident.IncidentId,
                IncidentDocumentId = incident.IncidentDocumentId
            };
        }

        public async Task<List<GetIncidentDto>> GetAllIncidentsAsync()
        {
            var incidents = await _incidentRepository.GetAllAsync();

            return incidents.Select(i => new GetIncidentDto
            {
                IncidentId = i.IncidentId,
                IncidentDocumentId = i.IncidentDocumentId
            }).ToList();
        }

        public async Task<int> CreateIncidentAsync(CreateIncidentDto incidentDto)
        {
            _ = await _incidentDocumentService.GetIncidentDocumentByIdAsync(incidentDto.IncidentDocumentId) ??
                throw new Exception("IncidentDocument not found");

            var incident = new Incident
            {
                IncidentDocumentId = incidentDto.IncidentDocumentId
            };

            await _incidentRepository.AddAsync(incident);

            return incident.IncidentId;
        }

        public async Task UpdateIncidentAsync(int incidentId, UpdateIncidentDto incidentDto)
        {
            var incident = await _incidentRepository.GetByIdAsync(incidentId) ??
                throw new Exception("Incident not found");

            _ = await _incidentDocumentService.GetIncidentDocumentByIdAsync(incidentDto.IncidentDocumentId) ??
                throw new Exception("IncidentDocument not found");

            incident.IncidentDocumentId = incidentDto.IncidentDocumentId;

            await _incidentRepository.UpdateAsync(incident);
        }

        public async Task DeleteIncidentAsync(int incidentId)
        {
            await _incidentRepository.DeleteAsync(incidentId);
        }
    }
}
