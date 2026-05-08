namespace ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierStatus
{
    public class GetCarrierStatusDto
    {
        public int CarrierStatusId { get; set; }
        public string StatusName { get; set; }
        public string Notes { get; set; }
    }
}
