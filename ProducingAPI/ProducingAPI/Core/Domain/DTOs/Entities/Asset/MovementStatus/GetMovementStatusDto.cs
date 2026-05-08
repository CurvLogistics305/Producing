namespace ProducingAPI.Core.Domain.DTOs.Entities.Asset.MovementStatus
{
    public class GetMovementStatusDto
    {
        public int MovementStatusId { get; set; }
        public DateTime StatusUpdatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string Value { get; set; }
    }
}
