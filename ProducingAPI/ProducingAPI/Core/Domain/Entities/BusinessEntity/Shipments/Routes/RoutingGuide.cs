using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Core.Domain.Entities.Global;
using ProducingAPI.Core.Domain.Entities.Global.Groups;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes
{
    public class RoutingGuide
    {
        [Key]
        public int RoutingGuideId { get; set; }

        public string CustomId { get; set; }  // Represents "customId"

        public string AuthorId { get; set; }
        [ForeignKey("AuthorId")]
        public User CreatedBy { get; set; }

        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        public int OriginId { get; set; }
        [ForeignKey("OriginId")]
        public Location Origin { get; set; }

        public int DestinationId { get; set; }
        [ForeignKey("DestinationId")]
        public Location Destination { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int ContractCount { get; set; }
        public string Name { get; set; }

        public int EquipmentId { get; set; }
        [ForeignKey("EquipmentId")]
        public Equipment Equipment { get; set; }

        public string Mode { get; set; }
        public string ServiceType { get; set; }
        public string Size { get; set; }
        public bool IsHazmat { get; set; }

        public int RoutingStatusId { get; set; }
        [ForeignKey("RoutingStatusId")]
        public RoutingStatus RoutingStatus { get; set; }

        public int RateRangeId { get; set; }
        [ForeignKey("RateRangeId")]
        public RateRange RateRange { get; set; }

        public bool LowCostPrecedence { get; set; }

        public ICollection<UserGroup> UserGroups { get; set; }
        public ICollection<RoutingSequence> RoutingSequences { get; set; }
    }
}
