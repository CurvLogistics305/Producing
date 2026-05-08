namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.ProductDocument
{
    public class GetProductDocumentDto
    {
        public int ProductDocumentId { get; set; }
        public int ProductId { get; set; }
        public int DocumentId { get; set; }
    }
}
