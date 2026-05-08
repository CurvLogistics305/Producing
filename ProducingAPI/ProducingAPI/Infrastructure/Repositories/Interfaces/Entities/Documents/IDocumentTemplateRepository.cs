using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Documents
{
    public interface IDocumentTemplateRepository : IBaseRepository<DocumentTemplate>
    {
        Task<PaginatedResult<GetDocumentTemplateDto>> GetTemplatesPaginatedAsync(DocumentTemplateQueryParameters parameters);
    }
}
