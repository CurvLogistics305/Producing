using ProducingAPI.Core.Domain.DTOs.BaseDTO;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Locations
{
    public class GetLocationDto : BaseEntityDto
    {
        public int LocationId { get; set; }
        public int? ContactInfoId { get; set; }

        public string Name { get; set; }
        public string LocationType { get; set; }

        public string HoursOfOperation { get; set; }
        public string ShippingHours { get; set; }
        public string ReceivingHours { get; set; }

        public bool CrossDock { get; set; }
        public bool ColdStorage { get; set; }
        public bool Warehouse { get; set; }
        public bool UseApptAsDwellTime { get; set; }

        public string LoCode { get; set; }
        public string SpecialInstructions { get; set; }
        public string Directions { get; set; }
        public string SchedulingInfo { get; set; }
        public string LtlShipmentService { get; set; }

        public string City { get; set; }
        public string State { get; set; }

        public decimal Lon { get; set; }
        public decimal Lat { get; set; }

        public string NextEta { get; set; }
        public string NextEtaCalVal { get; set; }
        public int NextArrivalTime { get; set; }
        public int NextMiles { get; set; }
    }
}
