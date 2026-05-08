using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products
{
    public class ProductNote
    {
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product Product { get; set; }

        public int NoteId { get; set; }
        [ForeignKey("NoteId")]
        public Note Note { get; set; }
    }
}
