using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Core.Domain.Entities.Global;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents
{
    public class Document : BaseEntity
    {
        [Key]
        public int DocumentId { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public int DocTypeId { get; set; }
        [ForeignKey("DocTypeId")]
        public DocType DocType { get; set; }

        //public string UserId { get; set; }
        //[ForeignKey("UserId")]
        //public User User { get; set; }

        public ICollection<AppFile> Files { get; set; }
        public ICollection<OrderDocument> OrderDocuments { get; set; }
        public ICollection<ProductDocument> ProductDocuments { get; set; }
    }
}
