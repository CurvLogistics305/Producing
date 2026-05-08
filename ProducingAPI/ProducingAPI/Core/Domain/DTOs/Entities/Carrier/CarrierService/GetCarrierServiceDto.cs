namespace ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierService
{
    public class GetCarrierServiceDto
    {
        public string ServiceId { get; set; }
        public string ServiceCode { get; set; }
        public bool Deleted { get; set; }
    }
}
