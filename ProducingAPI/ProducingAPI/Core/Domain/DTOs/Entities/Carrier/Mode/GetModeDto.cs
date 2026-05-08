namespace ProducingAPI.Core.Domain.DTOs.Entities.Carrier.Mode
{
    public class GetModeDto
    {
        public int ModeId { get; set; }
        public string ModeCode { get; set; }
        public bool Deleted { get; set; }
    }
}
