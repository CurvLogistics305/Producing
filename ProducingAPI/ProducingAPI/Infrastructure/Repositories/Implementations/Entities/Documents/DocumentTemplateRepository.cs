using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Extensions.Queryables;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Documents;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Documents
{
    public class DocumentTemplateRepository(ApplicationDbContext context)
                : BaseRepository<DocumentTemplate>(context), IDocumentTemplateRepository
    {
        public async Task<PaginatedResult<GetDocumentTemplateDto>> GetTemplatesPaginatedAsync(DocumentTemplateQueryParameters parameters)
        {
            var query = _context.DocumentTemplates.AsQueryable();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.ToLower();
                query = query.Where(t => t.Name.ToLower().Contains(term) ||
                                         t.TemplateCode.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(parameters.Name))
                query = query.Where(t => t.Name.Contains(parameters.Name));

            if (!string.IsNullOrWhiteSpace(parameters.TemplateCode))
                query = query.Where(t => t.TemplateCode.Contains(parameters.TemplateCode));

            if (parameters.IsActive.HasValue)
                query = query.Where(t => t.IsActive == parameters.IsActive.Value);

            var sortMap = new Dictionary<string, Expression<Func<DocumentTemplate, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Name"] = t => t.Name,
                ["CreatedDate"] = t => t.CreatedDate,
                ["TemplateCode"] = t => t.TemplateCode
            };

            Expression<Func<DocumentTemplate, GetDocumentTemplateDto>> projection = t => new GetDocumentTemplateDto
            {
                DocumentTemplateId = t.DocumentTemplateId,
                Name = t.Name,
                TemplateCode = t.TemplateCode,
                Version = t.Version,
                CssContent = t.CssContent,
                SchemaJson = t.SchemaJson,
                IsActive = t.IsActive,
                CreatedDate = t.CreatedDate,
                LastUpdatedOn = t.LastUpdatedOn,
                CreatedById = t.CreatedById,
                UpdatedById = t.UpdatedById
            };

            return await query.PaginateAsync(
                parameters.PageNumber, parameters.PageSize,
                parameters.SortBy, parameters.SortDirection,
                sortMap, projection);
        }
    }
}
