using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders
{
    public class Contributor
    {
        [Key]
        public int ContributorId { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
    }
}
