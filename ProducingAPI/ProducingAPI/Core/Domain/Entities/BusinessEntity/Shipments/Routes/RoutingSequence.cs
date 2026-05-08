using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes
{
    public class RoutingSequence
    {
        [Key]
        public int RoutingSequenceId { get; set; }

        public string RoutingSequenceType { get; set; }
        public int Sequence { get; set; }
        public int Rate { get; set; }
        public int Duration { get; set; }

        public ICollection<Carrier> Carriers { get; set; }
        public ICollection<Email> Emails { get; set; }
    }
}
