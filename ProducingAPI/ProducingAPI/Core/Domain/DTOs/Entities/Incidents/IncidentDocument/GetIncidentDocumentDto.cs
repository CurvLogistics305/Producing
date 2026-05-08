namespace ProducingAPI.Core.Domain.DTOs.Entities.Incidents.IncidentDocument
{
    public class GetIncidentDocumentDto
    {
        public int IncidentDocumentId { get; set; }
        public string Desc { get; set; }
        public string Incident { get; set; }
        public int ReasonId { get; set; }
        public string ResponsibleParty { get; set; }
        public string Severity { get; set; }  // GET-only
        public string IncidentType { get; set; }  // GET-only
        public string IncidentPhase { get; set; }  // GET-only
        public int? TaskId { get; set; }
        public DateTime ReportedDate { get; set; }
        public string AffectedEntity { get; set; }
        public bool? IsLockoutIncident { get; set; }  // GET-only
    }
}
