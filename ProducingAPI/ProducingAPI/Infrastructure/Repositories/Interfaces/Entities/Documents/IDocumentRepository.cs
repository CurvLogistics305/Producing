using ProducingAPI.Core.Domain.DTOs.Entities.Document;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Documents
{
    public interface IDocumentRepository : IBaseRepository<Document>
    {
        Task<List<Document>> SearchAsync(string query, int take = 5);
        Task<GetDocumentDto?> GetDocumentDetailsByIdAsync(int documentId);
        Task<PaginatedResult<GetDocumentDto>> GetDocumentsPaginatedAsync(DocumentQueryParameters parameters);
        // Additional methods specific to Document can be added here
        Task<List<GetDocumentDto>> GetDocumentsByUserIdAsync(string userId);
    }
}
