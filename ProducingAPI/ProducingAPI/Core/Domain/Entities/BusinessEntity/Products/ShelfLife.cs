using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products
{
    public class ShelfLife
    {
        [Key]
        public int ShelfLifeId { get; set; }
        public int Value { get; set; }
        public string ShelfLifeType { get; set; }
    }
}
