using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderDocument;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;

namespace ProducingAPI.Controllers.Entity.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDocumentsController(IOrderDocumentService orderDocumentService) : ControllerBase
    {
        private readonly IOrderDocumentService _orderDocumentService = orderDocumentService;

        [HttpGet]
        public async Task<IActionResult> GetAllOrderDocuments()
        {
            var orderDocuments = await _orderDocumentService.GetAllOrderDocumentsAsync();
            return Ok(orderDocuments);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderDocument([FromBody] CreateOrderDocumentDto orderDocumentDto)
        {
            await _orderDocumentService.CreateOrderDocumentAsync(orderDocumentDto);
            return CreatedAtAction(nameof(GetAllOrderDocuments), null);
        }

        [HttpDelete("{orderId}/{documentId}")]
        public async Task<IActionResult> DeleteOrderDocument(int orderId, int documentId)
        {
            await _orderDocumentService.DeleteOrderDocumentAsync(orderId, documentId);
            return NoContent();
        }
    }
}
