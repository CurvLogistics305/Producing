using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocType;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Documents
{
    public interface IDocTypeService
    {
        Task<int> CreateDocTypeAsync(CreateDocTypeDto docTypeDto);
        Task DeleteDocTypeAsync(int docTypeId);
        Task<List<GetDocTypeDto>> GetAllDocTypesAsync();
        Task<GetDocTypeDto> GetDocTypeByIdAsync(int docTypeId);
        Task UpdateDocTypeAsync(int docTypeId, UpdateDocTypeDto docTypeDto);
    }
}
