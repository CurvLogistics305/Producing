namespace ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.MonetaryValue
{
    public class GetMonetaryValueDto
    {
        public int MonetaryValueId { get; set; }
        public double Value { get; set; }
        public string Unit { get; set; }
    }
}
