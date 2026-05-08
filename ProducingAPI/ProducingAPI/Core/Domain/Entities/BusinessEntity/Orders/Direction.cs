using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders
{
    public class Direction
    {
        [Key]
        public int DirectionId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
