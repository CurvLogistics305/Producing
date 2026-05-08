using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderRoute;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;

namespace ProducingAPI.Controllers.Entity.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderRoutesController(IOrderRouteService orderRouteService) : ControllerBase
    {
        private readonly IOrderRouteService _orderRouteService = orderRouteService;

        [HttpGet]
        public async Task<IActionResult> GetAllOrderRoutes()
        {
            var orderRoutes = await _orderRouteService.GetAllOrderRoutesAsync();
            return Ok(orderRoutes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderRoute([FromBody] CreateOrderRouteDto orderRouteDto)
        {
            await _orderRouteService.CreateOrderRouteAsync(orderRouteDto);
            return CreatedAtAction(nameof(GetAllOrderRoutes), null);
        }

        [HttpDelete("{orderId}/{routeId}")]
        public async Task<IActionResult> DeleteOrderRoute(int orderId, int routeId)
        {
            await _orderRouteService.DeleteOrderRouteAsync(orderId, routeId);
            return NoContent();
        }
    }
}
