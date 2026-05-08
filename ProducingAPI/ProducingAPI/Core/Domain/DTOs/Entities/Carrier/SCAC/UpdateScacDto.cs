namespace ProducingAPI.Core.Domain.DTOs.Entities.Carrier.SCAC
{
    public class UpdateScacDto
    {
        public string ScacCode { get; set; }
        public bool Active { get; set; }
        public bool Deleted { get; set; }
    }
}
