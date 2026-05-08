namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderDocument
{
    public class GetOrderDocumentDto
    {
        public int OrderDocumentId { get; set; }
        public int OrderId { get; set; }
        public int DocumentId { get; set; }
    }
}
