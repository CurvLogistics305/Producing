namespace ProducingAPI.Core.Domain.DTOs.Entities.Incidents.Reason
{
    public class GetReasonDto
    {
        public int ReasonId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string EdiCode { get; set; }
    }
}
