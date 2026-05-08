using Microsoft.AspNetCore.Mvc;
using ProducingAPI.AppFiles.DocumentTemplates.Invoice.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.Invoice.Services;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate.QueryParameters;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents;
using ProducingAPI.Core.Services.FileHandler;

namespace ProducingAPI.Controllers.Entity.Documents
{
    //NOTE: To be completely removed
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentTemplatesController(
        IDocumentTemplateService documentTemplateService,
        IDocumentInstanceService documentInstanceService
        ) : ControllerBase
    {
        private readonly IDocumentTemplateService _documentTemplateService = documentTemplateService;
        private readonly IDocumentInstanceService _documentInstanceService = documentInstanceService;

        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedTemplates([FromQuery] DocumentTemplateQueryParameters parameters)
        {
            var result = await _documentTemplateService.GetTemplatesPaginatedAsync(parameters);
            return Ok(result);
        }

        //To be removed
        [HttpGet] public Task<List<GetDocumentTemplateDto>> GetAll([FromQuery] string? code) => _documentTemplateService.GetAllAsync(code);

        [HttpGet("{id}")] public Task<GetDocumentTemplateDto> Get(int id) => _documentTemplateService.GetAsync(id);

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDocumentTemplateDto dto)
        {
            var id = await _documentTemplateService.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id }, await _documentTemplateService.GetAsync(id));
        }

        [HttpPut("{id}")] public Task Update(int id, [FromBody] UpdateDocumentTemplateDto dto) => _documentTemplateService.UpdateAsync(id, dto);

        [HttpDelete("{id}")] public Task Delete(int id) => _documentTemplateService.DeleteAsync(id);

        //Document Generation Endpoints

        // ---------------------------
        //  Generate Invoice Document
        // ---------------------------
        [HttpPost("generate-invoice")]
        public async Task<IActionResult> GenerateInvoice([FromBody] CreateDocumentInstanceDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid invoice data.");

            // 1. Create instance (this will generate PDF, save file, and create DB record)
            var instanceId = await _documentInstanceService.CreateAsync(dto);

            // 2. Retrieve the created instance to return metadata
            var instance = await _documentInstanceService.GetAsync(instanceId);

            // 3. Return summary info for frontend
            return Ok(new
            {
                message = "Invoice generated successfully",
                instance.DocumentInstanceId,
                instance.FileId,
                instance.FilePath,
                previewUrl = $"{Request.Scheme}://{Request.Host}/api/files/download/{instance.FileId}"
            });
        }
    }
}
