using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products
{
    public class FreightClass
    {
        [Key]
        public int FreightClassId { get; set; }

        public string Key { get; set; }
        public int Value { get; set; }
    }
}
