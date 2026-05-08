namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.FlexAttribute
{
    public class UpdateFlexAttributeDto
    {
        public string Type { get; set; }
        public bool Active { get; set; }
        public bool Value { get; set; }
        public int FieldId { get; set; }
        public int AccountId { get; set; }
        public int? OrderId { get; set; }
    }
}
