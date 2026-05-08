namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.FlexAttribute.Field
{
    public class UpdateFieldDto
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public string Scope { get; set; }
        public string Type { get; set; }
        public bool Shareable { get; set; }
        public bool Filterable { get; set; }
        public bool IsMultiUse { get; set; }
    }
}
