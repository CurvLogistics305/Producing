namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RoutingSequence
{
    public class GetRoutingSequenceDto
    {
        public int RoutingSequenceId { get; set; }
        public string RoutingSequenceType { get; set; }
        public int Sequence { get; set; }
        public int Rate { get; set; }
        public int Duration { get; set; }

        public ICollection<int> CarrierIds { get; set; } // Injected Carrier DTO
        public ICollection<int> EmailIds { get; set; } // Injected Email DTO
    }
}
