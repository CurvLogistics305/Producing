using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Orders
{
    public class OrderShipmentRepository(ApplicationDbContext context) : BaseRepository<OrderShipment>(context), IOrderShipmentRepository
    {
        public async Task CreateOrderShipmentAsync(OrderShipment orderShipment)
        {
            _context.OrderShipments.Add(orderShipment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrderShipmentAsync(int orderId, int shipmentId)
        {
            var orderShipment = await GetOrderShipmentAsync(orderId, shipmentId);
            if (orderShipment != null)
            {
                _context.OrderShipments.Remove(orderShipment);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<OrderShipment>> GetAllOrderShipmentsAsync()
        {
            return await _context.OrderShipments
                .Include(os => os.Order)
                .Include(os => os.Shipment)
                .ToListAsync();
        }

        public async Task<OrderShipment> GetOrderShipmentAsync(int orderId, int shipmentId)
        {
            return await _context.OrderShipments
                .Include(os => os.Order)
                .Include(os => os.Shipment)
                .FirstOrDefaultAsync(os => os.OrderId == orderId && os.ShipmentId == shipmentId);
        }

        public async Task<List<OrderShipment>> GetOrdersByShipmentIdAsync(int shipmentId)
        {
            return await _context.OrderShipments
                .Include(op => op.Order)
                .Where(op => op.ShipmentId == shipmentId)
                .ToListAsync();
        }

        public async Task<List<OrderShipment>> GetShipmentsByOrderIdAsync(int orderId)
        {
            return await _context.OrderShipments
                .Include(op => op.Shipment)
                .Where(op => op.OrderId == orderId)
                .ToListAsync();
        }
    }
}
