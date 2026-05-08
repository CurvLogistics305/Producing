using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.ProductDocument;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;

namespace ProducingAPI.Controllers.Entity.Products
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductDocumentsController(IProductDocumentService productDocumentService) : ControllerBase
    {
        private readonly IProductDocumentService _productDocumentService = productDocumentService;

        [HttpGet]
        public async Task<IActionResult> GetAllProductDocuments()
        {
            var productDocuments = await _productDocumentService.GetAllProductDocumentsAsync();
            return Ok(productDocuments);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductDocument([FromBody] CreateProductDocumentDto productDocumentDto)
        {
            await _productDocumentService.CreateProductDocumentAsync(productDocumentDto);
            return CreatedAtAction(nameof(GetAllProductDocuments), null);
        }

        [HttpDelete("{productId}/{documentId}")]
        public async Task<IActionResult> DeleteProductDocument(int productId, int documentId)
        {
            await _productDocumentService.DeleteProductDocumentAsync(productId, documentId);
            return NoContent();
        }
    }
}
