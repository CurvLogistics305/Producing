namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.SpecialCondition
{
    public class UpdateSpecialConditionDto
    {
        public bool IsHazmat { get; set; }
        public bool IsOdorSensitive { get; set; }
        public bool IsPerishable { get; set; }
    }
}
