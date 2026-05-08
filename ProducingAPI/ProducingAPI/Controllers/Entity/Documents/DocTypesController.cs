using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocType;
using ProducingAPI.Core.Services.Entities.Interfaces.Documents;

namespace ProducingAPI.Controllers.Entity.Documents
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocTypesController(IDocTypeService docTypeService) : ControllerBase
    {
        private readonly IDocTypeService _docTypeService = docTypeService;

        [HttpGet("{docTypeId}")]
        public async Task<IActionResult> GetDocTypeById(int docTypeId)
        {
            var docType = await _docTypeService.GetDocTypeByIdAsync(docTypeId);

            if (docType == null)
                return NotFound();

            return Ok(docType);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDocTypes()
        {
            var docTypes = await _docTypeService.GetAllDocTypesAsync();
            return Ok(docTypes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDocType([FromBody] CreateDocTypeDto docTypeDto)
        {
            var createdDocTypeId = await _docTypeService.CreateDocTypeAsync(docTypeDto);
            var createdDocType = await _docTypeService.GetDocTypeByIdAsync(createdDocTypeId);

            if (createdDocType == null)
                return NotFound();

            return CreatedAtAction(nameof(GetDocTypeById), new { docTypeId = createdDocTypeId }, createdDocType);
        }


        [HttpPut("{docTypeId}")]
        public async Task<IActionResult> UpdateDocType(int docTypeId, [FromBody] UpdateDocTypeDto docTypeDto)
        {
            await _docTypeService.UpdateDocTypeAsync(docTypeId, docTypeDto);
            return NoContent();
        }

        [HttpDelete("{docTypeId}")]
        public async Task<IActionResult> DeleteDocType(int docTypeId)
        {
            await _docTypeService.DeleteDocTypeAsync(docTypeId);
            return NoContent();
        }
    }
}
