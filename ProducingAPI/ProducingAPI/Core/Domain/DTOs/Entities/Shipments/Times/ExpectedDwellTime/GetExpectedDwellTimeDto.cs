namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Times.ExpectedDwellTime
{
    public class GetExpectedDwellTimeDto
    {
        public int ExpectedDwellTimeId { get; set; }
        public int Value { get; set; }
        public string Units { get; set; }
    }
}
