using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents
{
    public interface IDocumentTemplateService
    {
        Task<int> CreateAsync(CreateDocumentTemplateDto dto);
        Task UpdateAsync(int id, UpdateDocumentTemplateDto dto);
        Task DeleteAsync(int id);
        Task<GetDocumentTemplateDto> GetAsync(int id);
        Task<List<GetDocumentTemplateDto>> GetAllAsync(string? code = null);
        Task<PaginatedResult<GetDocumentTemplateDto>> GetTemplatesPaginatedAsync(DocumentTemplateQueryParameters parameters);
    }
}
