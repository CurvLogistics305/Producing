using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderShipment;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;

namespace ProducingAPI.Controllers.Entity.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderShipmentsController : ControllerBase
    {
        private readonly IOrderShipmentService _orderShipmentService;

        public OrderShipmentsController(IOrderShipmentService orderShipmentService)
        {
            _orderShipmentService = orderShipmentService;
        }

        [HttpGet("{orderId}/{shipmentId}")]
        public async Task<IActionResult> GetOrderShipment(int orderId, int shipmentId)
        {
            try
            {
                var orderShipment = await _orderShipmentService.GetOrderShipmentAsync(orderId, shipmentId);
                return Ok(orderShipment);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrderShipments()
        {
            var orderShipments = await _orderShipmentService.GetAllOrderShipmentsAsync();
            return Ok(orderShipments);
        }

        [HttpGet("orders/{shipmentId}")]
        public async Task<IActionResult> GetOrdersByShipmentId(int shipmentId)
        {
            var orderIds = await _orderShipmentService.GetOrdersByShipmentIdAsync(shipmentId);
            return Ok(orderIds);
        }

        [HttpGet("shipments/{orderId}")]
        public async Task<IActionResult> GetShipmentsByOrderId(int orderId)
        {
            var shipmentIds = await _orderShipmentService.GetShipmentsByOrderIdAsync(orderId);
            return Ok(shipmentIds);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderShipment([FromBody] CreateOrderShipmentDto orderShipmentDto)
        {
            try
            {
                await _orderShipmentService.CreateOrderShipmentAsync(orderShipmentDto);
                return CreatedAtAction(nameof(GetOrderShipment), new { orderId = orderShipmentDto.OrderId, shipmentId = orderShipmentDto.ShipmentId }, orderShipmentDto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{orderId}/{shipmentId}")]
        public async Task<IActionResult> DeleteOrderShipment(int orderId, int shipmentId)
        {
            try
            {
                await _orderShipmentService.DeleteOrderShipmentAsync(orderId, shipmentId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
