using ProducingAPI.Core.Domain.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders
{
    public class OrderPhytoCertificate : BaseEntity
    {
        [Key]
        public int OrderPhytoCertificateId { get; set; }

        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public Order Order { get; set; }

        // Phytosanitary Certificate
        public DateTime? InspectionDate { get; set; }
        public string? InspectionTime { get; set; }
        public string? TransportMethod { get; set; }
        public string? LoadingPort { get; set; }
        public string? CountryOfDest { get; set; }
        public string? PortOfEntry { get; set; }
        public string? InspectionCo { get; set; }
        public string? CommentsAndCustomDescription { get; set; }

        // Customs Certificate
        public string? Origin { get; set; }
        public string? Fda { get; set; }
        public string? ExportCarrier { get; set; }
        public string? FlightNumber { get; set; }
        public string? IrsNumber { get; set; }
        public string? PortOfEntryCustoms { get; set; }
        public string? Customs { get; set; }
    }
}
