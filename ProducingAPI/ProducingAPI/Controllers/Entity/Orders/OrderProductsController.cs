using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderProduct;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;

namespace ProducingAPI.Controllers.Entity.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderProductsController(IOrderProductService orderProductService) : ControllerBase
    {
        private readonly IOrderProductService _orderProductService = orderProductService;

        //[HttpGet("{orderId}/{productId}")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderProduct(int id)//(int orderId, int productId)
        {
            try
            {
                var orderProduct = await _orderProductService.GetOrderProductAsync(id);//(orderId, productId);
                return Ok(orderProduct);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrderProducts()
        {
            var orderProducts = await _orderProductService.GetAllOrderProductsAsync();
            return Ok(orderProducts);
        }

        [HttpGet("orders/{productId}")]
        public async Task<IActionResult> GetOrderIdsByProductId(int productId)
        {
            var orderIds = await _orderProductService.GetOrderIdsByProductIdAsync(productId);
            return Ok(orderIds);
        }

        [HttpGet("products/{orderId}")]
        public async Task<IActionResult> GetProductIdsByOrderId(int orderId)
        {
            var productIds = await _orderProductService.GetProductIdsByOrderIdAsync(orderId);
            return Ok(productIds);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderProduct([FromBody] CreateOrderProductDto orderProductDto)
        {
            try
            {
                await _orderProductService.CreateOrderProductAsync(orderProductDto);
                return CreatedAtAction(nameof(GetOrderProduct), new { orderId = orderProductDto.OrderId, productId = orderProductDto.ProductId }, orderProductDto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> CreateBulkOrderProducts([FromBody] List<CreateOrderProductDto> orderProducts)
        {
            try
            {
                await _orderProductService.AddOrderProductsAsync(orderProducts);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //[HttpDelete("{orderId}/{productId}")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderProduct(int id)//(int orderId, int productId)
        {
            try
            {
                await _orderProductService.DeleteOrderProductAsync(id);//(orderId, productId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
