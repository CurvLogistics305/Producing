using ProducingAPI.Core.Domain.DTOs.Entities.Document;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.GlobalSearch;
using ProducingAPI.Core.Domain.DTOs.Responses;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents
{
    public interface IDocumentService
    {
        Task<List<SearchItemDto>> SearchAsync(string query);
        Task<int> CreateDocumentAsync(CreateDocumentDto dto);
        Task DeleteDocumentAsync(int documentId);
        Task<GetDocumentDto> GetDocumentByIdAsync(int documentId);
        Task<List<GetDocumentDto>> GetDocumentsByUserIdAsync(string userId);
        Task<PaginatedResult<GetDocumentDto>> GetDocumentsPaginatedAsync(DocumentQueryParameters parameters);
        Task UpdateDocumentAsync(int documentId, UpdateDocumentDto dto);
    }
}
