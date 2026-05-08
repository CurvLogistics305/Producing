using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderDocument;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Orders
{
    public interface IOrderDocumentService
    {
        Task CreateOrderDocumentAsync(CreateOrderDocumentDto orderDocumentDto);
        Task DeleteOrderDocumentAsync(int orderId, int documentId);
        Task<List<GetOrderDocumentDto>> GetAllOrderDocumentsAsync();
        Task<List<int>> GetDocumentIdsByOrderIdAsync(int orderId);
        Task<List<int>> GetOrderIdsByDocumentIdAsync(int documentId);
    }
}
