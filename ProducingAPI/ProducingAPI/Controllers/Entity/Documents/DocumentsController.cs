using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Document;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.QueryParameters;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents;

namespace ProducingAPI.Controllers.Entity.Documents
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController(IDocumentService documentService) : ControllerBase
    {
        private readonly IDocumentService _documentService = documentService;

        // PAGED
        [HttpGet("paged")]
        public async Task<IActionResult> GetDocuments([FromQuery] DocumentQueryParameters parameters)
        {
            var result = await _documentService.GetDocumentsPaginatedAsync(parameters);
            return Ok(result);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<ActionResult<GetDocumentDto>> GetDocument(int id)
        {
            try
            {
                var document = await _documentService.GetDocumentByIdAsync(id);
                return Ok(document);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> CreateDocument([FromBody] CreateDocumentDto dto)
        {
            try
            {
                var id = await _documentService.CreateDocumentAsync(dto);
                var created = await _documentService.GetDocumentByIdAsync(id);

                return CreatedAtAction(nameof(GetDocument), new { id }, created);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDocument(int id, [FromBody] UpdateDocumentDto dto)
        {
            try
            {
                await _documentService.UpdateDocumentAsync(id, dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                if (ex.Message == "Document not found")
                    return NotFound(new { message = ex.Message });

                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            try
            {
                await _documentService.DeleteDocumentAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // BY USER
        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetDocumentsByUserId(string userId)
        {
            var documents = await _documentService.GetDocumentsByUserIdAsync(userId);
            return Ok(documents);
        }
    }
}
