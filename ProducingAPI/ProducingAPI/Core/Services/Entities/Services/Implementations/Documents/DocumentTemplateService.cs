using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Documents;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Documents
{
    public class DocumentTemplateService(IDocumentTemplateRepository documentTemplateRepository) : IDocumentTemplateService
    {
        private readonly IDocumentTemplateRepository _documentTemplateRepository = documentTemplateRepository;

        public async Task<int> CreateAsync(CreateDocumentTemplateDto dto)
        {
            var t = new DocumentTemplate
            {
                Name = dto.Name,
                TemplateCode = dto.TemplateCode,
                Version = dto.Version,
                HtmlContent = dto.HtmlContent,
                CssContent = dto.CssContent,
                SchemaJson = dto.SchemaJson,
                IsActive = dto.IsActive
            };

            await _documentTemplateRepository.AddAsync(t);
            return t.DocumentTemplateId;
        }

        public async Task UpdateAsync(int id, UpdateDocumentTemplateDto dto)
        {
            var t = await _documentTemplateRepository.GetByIdAsync(id) ?? throw new Exception("Template not found");
            t.Name = dto.Name;
            t.TemplateCode = dto.TemplateCode;
            t.Version = dto.Version;
            t.HtmlContent = dto.HtmlContent;
            t.CssContent = dto.CssContent;
            t.SchemaJson = dto.SchemaJson;
            t.IsActive = dto.IsActive;

            await _documentTemplateRepository.UpdateAsync(t);
        }

        public Task DeleteAsync(int id) => _documentTemplateRepository.DeleteAsync(id);

        public async Task<GetDocumentTemplateDto> GetAsync(int id)
        {
            var t = await _documentTemplateRepository.GetByIdAsync(id) ?? throw new Exception("Template not found");
            return new GetDocumentTemplateDto
            {
                DocumentTemplateId = t.DocumentTemplateId,
                Name = t.Name,
                TemplateCode = t.TemplateCode,
                Version = t.Version,
                CssContent = t.CssContent,
                SchemaJson = t.SchemaJson,
                IsActive = t.IsActive
            };
        }

        public async Task<List<GetDocumentTemplateDto>> GetAllAsync(string? code = null)
        {
            var q = _documentTemplateRepository.Find(x => string.IsNullOrEmpty(code) || x.TemplateCode == code);
            var list = await q.OrderBy(x => x.TemplateCode).ThenByDescending(x => x.Version).ToListAsync();
            return [.. list.Select(t => new GetDocumentTemplateDto
            {
                DocumentTemplateId = t.DocumentTemplateId,
                Name = t.Name,
                TemplateCode = t.TemplateCode,
                Version = t.Version,
                CssContent = t.CssContent,
                SchemaJson = t.SchemaJson,
                IsActive = t.IsActive
            })];
        }

        public async Task<PaginatedResult<GetDocumentTemplateDto>> GetTemplatesPaginatedAsync(DocumentTemplateQueryParameters parameters)
        {
            return await _documentTemplateRepository.GetTemplatesPaginatedAsync(parameters);
        }
    }
}
