namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.SpecialCondition
{
    public class GetSpecialConditionDto
    {
        public int SpecialConditionId { get; set; }
        public bool IsHazmat { get; set; }
        public bool IsOdorSensitive { get; set; }
        public bool IsPerishable { get; set; }
    }
}
