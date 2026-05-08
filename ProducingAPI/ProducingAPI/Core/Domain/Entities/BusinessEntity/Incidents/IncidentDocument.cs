using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TaskEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Tasks.Task;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Incidents
{
    public class IncidentDocument
    {
        [Key]
        public int IncidentDocumentId { get; set; }

        // Common fields for both POST and GET
        public string Desc { get; set; }
        public string Incident { get; set; }

        public int ReasonId { get; set; }
        [ForeignKey("ReasonId")]
        public Reason Reason { get; set; }

        public string ResponsibleParty { get; set; }

        // GET-only fields
        public string Severity { get; set; }  // Only in GET
        public string IncidentType { get; set; }  // Only in GET
        public string IncidentPhase { get; set; }  // Only in GET

        public int? TaskId { get; set; }
        [ForeignKey("TaskId")]
        public TaskEntity Task { get; set; }

        public DateTime ReportedDate { get; set; }

        //TBD, could be changed to Customer
        public string AffectedEntity { get; set; }

        // GET-only fields
        public bool? IsLockoutIncident { get; set; }  // Nullable because only in GET
    }
}
