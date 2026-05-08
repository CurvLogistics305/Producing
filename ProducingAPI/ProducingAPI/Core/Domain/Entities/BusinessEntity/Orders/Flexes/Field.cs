using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.Flexes
{
    public class Field
    {
        [Key]
        public int FieldId { get; set; }
        public string Key { get; set; }
        public string Name { get; set; }
        public string Scope { get; set; }
        public string Type { get; set; }
        public bool Shareable { get; set; }
        public bool Filterable { get; set; }
        public bool IsMultiUse { get; set; }
    }
}
