using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Incidents
{
    public class Incident //A.K.A Exception
    {
        [Key]
        public int IncidentId { get; set; }

        public int IncidentDocumentId { get; set; }
        [ForeignKey("IncidentDocumentId")]
        public IncidentDocument IncidentDocument { get; set; }
    }
}
