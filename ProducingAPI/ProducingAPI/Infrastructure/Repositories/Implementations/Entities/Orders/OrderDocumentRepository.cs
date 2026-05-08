using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Orders
{
    public class OrderDocumentRepository(ApplicationDbContext context) : BaseRepository<OrderDocument>(context), IOrderDocumentRepository
    {
        public async Task CreateOrderDocumentAsync(OrderDocument orderDocument)
        {
            _context.OrderDocuments.Add(orderDocument);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrderDocumentAsync(int orderId, int documentId)
        {
            var orderDocument = await GetOrderDocumentAsync(orderId, documentId);

            if (orderDocument != null)
            {
                _context.OrderDocuments.Remove(orderDocument);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<OrderDocument>> GetAllOrderDocumentsAsync()
        {
            return await _context.OrderDocuments
                .Include(od => od.Order)
                .Include(od => od.Document)
                .ToListAsync();
        }

        public async Task<OrderDocument> GetOrderDocumentAsync(int orderId, int documentId)
        {
            return await _context.OrderDocuments
                .Include(od => od.Order)
                .Include(od => od.Document)
                .FirstOrDefaultAsync(od => od.OrderId == orderId && od.DocumentId == documentId);
        }

        public async Task<List<OrderDocument>> GetDocumentsByOrderIdAsync(int orderId)
        {
            return await _context.OrderDocuments
                .Include(od => od.Document)
                .Where(od => od.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<List<OrderDocument>> GetOrdersByDocumentIdAsync(int documentId)
        {
            return await _context.OrderDocuments
                .Include(od => od.Order)
                .Where(od => od.DocumentId == documentId)
                .ToListAsync();
        }
    }
}
