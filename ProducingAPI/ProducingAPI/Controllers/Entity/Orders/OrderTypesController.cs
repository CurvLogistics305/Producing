using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderType;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;

namespace ProducingAPI.Controllers.Entity.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderTypesController(IOrderTypeService orderTypeService) : ControllerBase
    {
        private readonly IOrderTypeService _orderTypeService = orderTypeService;

        [HttpGet("{orderTypeId}")]
        public async Task<IActionResult> GetOrderTypeById(int orderTypeId)
        {
            var orderType = await _orderTypeService.GetOrderTypeByIdAsync(orderTypeId);

            if (orderType == null)
                return NotFound();

            return Ok(orderType);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrderTypes()
        {
            var orderTypes = await _orderTypeService.GetAllOrderTypesAsync();
            return Ok(orderTypes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderType([FromBody] CreateOrderTypeDto orderTypeDto)
        {
            var createdOrderTypeId = await _orderTypeService.CreateOrderTypeAsync(orderTypeDto);
            var createdOrderType = await _orderTypeService.GetOrderTypeByIdAsync(createdOrderTypeId);

            return CreatedAtAction(nameof(GetOrderTypeById), new { orderTypeId = createdOrderTypeId }, createdOrderType);
        }

        [HttpPut("{orderTypeId}")]
        public async Task<IActionResult> UpdateOrderType(int orderTypeId, [FromBody] UpdateOrderTypeDto orderTypeDto)
        {
            await _orderTypeService.UpdateOrderTypeAsync(orderTypeId, orderTypeDto);
            return NoContent();
        }

        [HttpDelete("{orderTypeId}")]
        public async Task<IActionResult> DeleteOrderType(int orderTypeId)
        {
            await _orderTypeService.DeleteOrderTypeAsync(orderTypeId);
            return NoContent();
        }
    }
}
