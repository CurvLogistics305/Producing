using Microsoft.AspNetCore.Mvc;
using System.Net;
using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.DTOs;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance.QueryParameters;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents;
using ProducingAPI.Core.Services.FileHandler;
using ProducingAPI.Core.Services.Mail;
using System.Text.Json;

namespace ProducingAPI.Controllers.Entity.Documents
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentInstancesController(
        IDocumentInstanceService documentInstanceService,
        IFileService fileService,
        IMailService mailService) : ControllerBase
    {
        private readonly IDocumentInstanceService _documentInstanceService = documentInstanceService;
        private readonly IFileService _fileService = fileService;
        private readonly IMailService _mailService = mailService;

        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedInstances([FromQuery] DocumentInstanceQueryParameters parameters)
        {
            var result = await _documentInstanceService.GetInstancesPaginatedAsync(parameters);
            return Ok(result);
        }

        [HttpGet("{id}")] public Task<GetDocumentInstanceDto> Get(int id) => _documentInstanceService.GetAsync(id);

        [HttpGet("by-template/{templateId}")]
        public Task<List<GetDocumentInstanceDto>> ByTemplate(int templateId) => _documentInstanceService.GetByTemplateAsync(templateId);

        [HttpGet("by-order/{orderId}")]
        public Task<List<GetDocumentInstanceDto>> ByOrder(int orderId) => _documentInstanceService.GetByOrderAsync(orderId);

        [HttpGet("by-credit-application/{creditApplicationId}")]
        public Task<List<GetDocumentInstanceDto>> ByCreditApplication(int creditApplicationId)
            => _documentInstanceService.GetByCustomerCreditApplicationAsync(creditApplicationId);

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDocumentInstanceDto dto)
        {
            var id = await _documentInstanceService.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id }, await _documentInstanceService.GetAsync(id));
        }

        [HttpPut("{id}")]
        public Task Update(int id, [FromBody] UpdateDocumentInstanceDto dto) => _documentInstanceService.UpdateAsync(id, dto);

        [HttpDelete("{id}")]
        public Task Delete(int id) => _documentInstanceService.DeleteAsync(id);

        //SHIPPER SPECIFIC
        [HttpPost("shipper-confirmations")]
        public async Task<IActionResult> CreateShipperConfirmations([FromBody] CreateShipperConfirmationsRequestDto dto)
        {
            var ids = await _documentInstanceService.CreateShipperConfirmationsAsync(dto);
            return Ok(ids);
        }

        // Live preview without persisting
        [HttpPost("preview-html")]
        public Task<string> PreviewHtml([FromQuery] int templateId, [FromBody] JsonElement data)
            => _documentInstanceService.PreviewHtmlAsync(templateId, data.GetRawText());

        // Generate and attach PDF to instance (returns FileId)
        [HttpPost("{id}/export-pdf")]
        public Task<Guid> ExportPdf(int id) => _documentInstanceService.GeneratePdfAsync(id);

        [HttpPost("{id}/send-email")]
        public async Task<IActionResult> SendEmail(int id, [FromBody] SendDocumentEmailDto dto)
        {
            if (dto.ToEmails.Count == 0)
                return BadRequest("At least one recipient email is required.");

            var instance = await _documentInstanceService.GetAsync(id);

            if (instance.FileId == null)
                return BadRequest("This document has no file attached. Generate the PDF first.");

            var base64 = await _fileService.ConvertFileToBase64(instance.FileId.Value);
            var encodedMessage = WebUtility.HtmlEncode(dto.Message)
                .Replace("&#10;", "<br/>")
                .Replace("\n", "<br/>");
            var html = $"<p>{encodedMessage}</p>";

            await _mailService.SendEmailToManyAsync(
                dto.ToEmails,
                dto.CcEmails.Count > 0 ? dto.CcEmails : null,
                instance.Title,
                html,
                base64,
                $"{instance.Title}.pdf",
                dto.ReplyToEmail
            );

            return Ok();
        }
    }
}
