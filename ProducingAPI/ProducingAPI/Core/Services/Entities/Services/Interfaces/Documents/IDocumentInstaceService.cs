using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.DTOs;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents
{
    public interface IDocumentInstanceService
    {
        Task<byte[]> GeneratePdfFromTemplateAsync(CreateDocumentInstanceDto dto);
        Task<int> CreateAsync(CreateDocumentInstanceDto dto);
        Task UpdateAsync(int id, UpdateDocumentInstanceDto dto);
        Task DeleteAsync(int id);
        Task<PaginatedResult<GetDocumentInstanceDto>> GetInstancesPaginatedAsync(DocumentInstanceQueryParameters parameters);
        Task<GetDocumentInstanceDto> GetAsync(int id);
        Task<List<GetDocumentInstanceDto>> GetByTemplateAsync(int templateId);
        Task<List<GetDocumentInstanceDto>> GetByOrderAsync(int orderId);
        Task<List<GetDocumentInstanceDto>> GetByCustomerCreditApplicationAsync(int creditApplicationId);

        //SHIPPER SPECIFIC
        Task<List<int>> CreateShipperConfirmationsAsync(CreateShipperConfirmationsRequestDto dto);

        Task<string> PreviewHtmlAsync(int templateId, string dataJson);
        Task<Guid> GeneratePdfAsync(int instanceId); // render & persist via FileService
    }
}
