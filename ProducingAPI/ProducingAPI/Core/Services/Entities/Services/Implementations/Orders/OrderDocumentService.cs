using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderDocument;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Orders
{
    public class OrderDocumentService(
                    IOrderDocumentRepository orderDocumentRepository
                    ) : IOrderDocumentService
    {
        private readonly IOrderDocumentRepository _orderDocumentRepository = orderDocumentRepository;

        public async Task<List<GetOrderDocumentDto>> GetAllOrderDocumentsAsync()
        {
            var orderDocuments = await _orderDocumentRepository.GetAllOrderDocumentsAsync();

            return [.. orderDocuments.Select(od => new GetOrderDocumentDto
            {
                OrderDocumentId = od.OrderDocumentId,
                OrderId = od.OrderId,
                DocumentId = od.DocumentId
            })];
        }

        public async Task<List<int>> GetOrderIdsByDocumentIdAsync(int documentId)
        {
            var orderDocuments = await _orderDocumentRepository.GetOrdersByDocumentIdAsync(documentId);
            return [.. orderDocuments.Select(od => od.OrderId)];
        }

        public async Task<List<int>> GetDocumentIdsByOrderIdAsync(int orderId)
        {
            var orderDocuments = await _orderDocumentRepository.GetDocumentsByOrderIdAsync(orderId);
            return [.. orderDocuments.Select(od => od.DocumentId)];
        }

        public async Task CreateOrderDocumentAsync(CreateOrderDocumentDto orderDocumentDto)
        {
            var orderDocument = new OrderDocument
            {
                OrderId = orderDocumentDto.OrderId,
                DocumentId = orderDocumentDto.DocumentId
            };

            await _orderDocumentRepository.CreateOrderDocumentAsync(orderDocument);
        }

        public async Task DeleteOrderDocumentAsync(int orderId, int documentId)
        {
            await _orderDocumentRepository.DeleteOrderDocumentAsync(orderId, documentId);
        }
    }
}
