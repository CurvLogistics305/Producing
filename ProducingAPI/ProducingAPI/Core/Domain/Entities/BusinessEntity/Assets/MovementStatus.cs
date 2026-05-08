using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets
{
    public class MovementStatus
    {
        [Key]
        public int MovementStatusId { get; set; }
        public DateTime StatusUpdatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string Value { get; set; }
    }
}
