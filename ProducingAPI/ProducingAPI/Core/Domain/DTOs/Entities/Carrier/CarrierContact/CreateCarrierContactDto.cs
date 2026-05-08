namespace ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierContact
{
    public class CreateCarrierContactDto
    {
        public string Name { get; set; }
        public int CarrierId { get; set; }
        public int ContactInfoId { get; set; }
    }
}
