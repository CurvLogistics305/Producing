using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Product_.ProductNote;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;

namespace ProducingAPI.Controllers.Entity.Products
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductNotesController : ControllerBase
    {
        private readonly IProductNoteService _productNoteService;

        public ProductNotesController(IProductNoteService productNoteService)
        {
            _productNoteService = productNoteService;
        }

        [HttpGet("{productId}/{noteId}")]
        public async Task<IActionResult> GetProductNoteByIds(int productId, int noteId)
        {
            var productNote = await _productNoteService.GetProductNoteByIdsAsync(productId, noteId);
            if (productNote == null)
                return NotFound();

            return Ok(productNote);
        }

        [HttpGet("by-product/{productId}")]
        public async Task<IActionResult> GetAllProductNotesByProductId(int productId)
        {
            var productNotes = await _productNoteService.GetAllProductNotesByProductIdAsync(productId);
            return Ok(productNotes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductNote([FromBody] CreateProductNoteDto productNoteDto)
        {
            await _productNoteService.CreateProductNoteAsync(productNoteDto);
            return CreatedAtAction(nameof(GetProductNoteByIds), new { productId = productNoteDto.ProductId, noteId = productNoteDto.NoteId }, productNoteDto);
        }

        [HttpDelete("{productId}/{noteId}")]
        public async Task<IActionResult> DeleteProductNote(int productId, int noteId)
        {
            await _productNoteService.DeleteProductNoteAsync(productId, noteId);
            return NoContent();
        }
    }
}
