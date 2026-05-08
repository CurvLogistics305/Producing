using ProducingAPI.Core.Domain.DTOs.Entities.Incidents.IncidentDocument;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Incidents;
using ProducingAPI.Core.Services.Entities.Interfaces.Incidents;
using ProducingAPI.Core.Services.Entities.Interfaces.Tasks;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Incidents;

namespace ProducingAPI.Core.Services.Entities.Implementations.Incidents
{
    public class IncidentDocumentService(
            IIncidentDocumentRepository incidentDocumentRepository,
            IReasonService reasonService,
            ITaskService taskService) : IIncidentDocumentService
    {
        private readonly IIncidentDocumentRepository _incidentDocumentRepository = incidentDocumentRepository;
        private readonly IReasonService _reasonService = reasonService;
        private readonly ITaskService _taskService = taskService;

        public async Task<GetIncidentDocumentDto> GetIncidentDocumentByIdAsync(int incidentDocumentId)
        {
            var incidentDocument = await _incidentDocumentRepository.GetByIdAsync(incidentDocumentId) ??
                throw new Exception("IncidentDocument not found");

            return new GetIncidentDocumentDto
            {
                IncidentDocumentId = incidentDocument.IncidentDocumentId,
                Desc = incidentDocument.Desc,
                Incident = incidentDocument.Incident,
                ReasonId = incidentDocument.ReasonId,
                ResponsibleParty = incidentDocument.ResponsibleParty,
                Severity = incidentDocument.Severity,
                IncidentType = incidentDocument.IncidentType,
                IncidentPhase = incidentDocument.IncidentPhase,
                ReportedDate = incidentDocument.ReportedDate,
                AffectedEntity = incidentDocument.AffectedEntity,
                IsLockoutIncident = incidentDocument.IsLockoutIncident,
                TaskId = incidentDocument.TaskId
            };
        }

        public async Task<List<GetIncidentDocumentDto>> GetAllIncidentDocumentsAsync()
        {
            var incidentDocuments = await _incidentDocumentRepository.GetAllAsync();

            return incidentDocuments.Select(id => new GetIncidentDocumentDto
            {
                IncidentDocumentId = id.IncidentDocumentId,
                Desc = id.Desc,
                Incident = id.Incident,
                ReasonId = id.ReasonId,
                ResponsibleParty = id.ResponsibleParty,
                Severity = id.Severity,
                IncidentType = id.IncidentType,
                IncidentPhase = id.IncidentPhase,
                ReportedDate = id.ReportedDate,
                AffectedEntity = id.AffectedEntity,
                IsLockoutIncident = id.IsLockoutIncident,
                TaskId = id.TaskId
            }).ToList();
        }

        public async Task<int> CreateIncidentDocumentAsync(CreateIncidentDocumentDto incidentDocumentDto)
        {
            var reason = await _reasonService.GetReasonByIdAsync(incidentDocumentDto.ReasonId);
            var task = await _taskService.GetTaskByIdAsync(incidentDocumentDto.TaskId.Value);

            if (reason == null || task == null) throw new Exception("Related entity not found");

            var incidentDocument = new IncidentDocument
            {
                Desc = incidentDocumentDto.Desc,
                Incident = incidentDocumentDto.Incident,
                ReasonId = incidentDocumentDto.ReasonId,
                ResponsibleParty = incidentDocumentDto.ResponsibleParty,
                Severity = incidentDocumentDto.Severity,
                IncidentType = incidentDocumentDto.IncidentType,
                IncidentPhase = incidentDocumentDto.IncidentPhase,
                ReportedDate = incidentDocumentDto.ReportedDate,
                AffectedEntity = incidentDocumentDto.AffectedEntity,
                IsLockoutIncident = incidentDocumentDto.IsLockoutIncident,
                TaskId = incidentDocumentDto.TaskId
            };

            await _incidentDocumentRepository.AddAsync(incidentDocument);

            return incidentDocument.IncidentDocumentId;
        }

        public async Task UpdateIncidentDocumentAsync(int incidentDocumentId, UpdateIncidentDocumentDto incidentDocumentDto)
        {
            var incidentDocument = await _incidentDocumentRepository.GetByIdAsync(incidentDocumentId) ??
                throw new Exception("IncidentDocument not found");

            var reason = await _reasonService.GetReasonByIdAsync(incidentDocumentDto.ReasonId);
            var task = await _taskService.GetTaskByIdAsync(incidentDocumentDto.TaskId.Value);
            if (reason == null || task == null) throw new Exception("Related entity not found");

            incidentDocument.Desc = incidentDocumentDto.Desc;
            incidentDocument.Incident = incidentDocumentDto.Incident;
            incidentDocument.ReasonId = incidentDocumentDto.ReasonId;
            incidentDocument.ResponsibleParty = incidentDocumentDto.ResponsibleParty;
            incidentDocument.Severity = incidentDocumentDto.Severity;
            incidentDocument.IncidentType = incidentDocumentDto.IncidentType;
            incidentDocument.IncidentPhase = incidentDocumentDto.IncidentPhase;
            incidentDocument.TaskId = incidentDocumentDto.TaskId;
            incidentDocument.ReportedDate = incidentDocumentDto.ReportedDate;
            incidentDocument.AffectedEntity = incidentDocumentDto.AffectedEntity;
            incidentDocument.IsLockoutIncident = incidentDocumentDto.IsLockoutIncident;

            await _incidentDocumentRepository.UpdateAsync(incidentDocument);
        }

        public async Task DeleteIncidentDocumentAsync(int incidentDocumentId)
        {
            await _incidentDocumentRepository.DeleteAsync(incidentDocumentId);
        }
    }
}
