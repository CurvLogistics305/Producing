namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RoutingGuide
{
    public class GetRoutingGuideDto
    {
        public int RoutingGuideId { get; set; }
        public string CustomId { get; set; }
        public string AuthorId { get; set; }
        public string AuthorName { get; set; }  // Injected User data
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }  // Injected Customer data
        public int OriginId { get; set; }
        //public GetLocationDto Origin { get; set; }  // Injected Location data
        public int DestinationId { get; set; }
        //public GetLocationDto Destination { get; set; }  // Injected Location data
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int ContractCount { get; set; }
        public string Name { get; set; }
        public int EquipmentId { get; set; }
        public string EquipmentType { get; set; }  // Injected Equipment data
        public string Mode { get; set; }
        public string ServiceType { get; set; }
        public string Size { get; set; }
        public bool IsHazmat { get; set; }
        public int RoutingStatusId { get; set; }
        public string RoutingStatus { get; set; }  // Injected RoutingStatus data
        public int RateRangeId { get; set; }
        //public GetRateRangeDto RateRange { get; set; }  // Injected RateRange data
        public bool LowCostPrecedence { get; set; }

        //NOTE: Review
        //public List<GetUserGroupDto> UserGroupIds { get; set; }  // Injected UserGroup data
        public ICollection<int> RoutingSequenceIds { get; set; }  // Injected RoutingSequence data
    }
}
