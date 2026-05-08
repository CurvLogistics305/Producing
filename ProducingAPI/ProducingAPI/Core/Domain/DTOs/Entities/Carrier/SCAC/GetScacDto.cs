namespace ProducingAPI.Core.Domain.DTOs.Entities.Carrier.SCAC
{
    public class GetScacDto
    {
        public string ScacId { get; set; }
        public string ScacCode { get; set; }
        public bool Deleted { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime LastUpdatedOn { get; set; }
    }
}
