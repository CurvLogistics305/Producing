using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents
{
    public class DocType
    {
        [Key]
        public int DocTypeId { get; set; }

        [Required]
        public string Type { get; set; }

        public string Description { get; set; }
    }
}
