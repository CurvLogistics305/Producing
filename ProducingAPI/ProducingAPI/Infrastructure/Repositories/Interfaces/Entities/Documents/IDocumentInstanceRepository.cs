using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Documents
{
    public interface IDocumentInstanceRepository : IBaseRepository<DocumentInstance>
    {
        Task<PaginatedResult<GetDocumentInstanceDto>> GetInstancesPaginatedAsync(DocumentInstanceQueryParameters parameters);
        Task<List<DocumentInstance>> GetByTemplateAsync(int templateId);
        Task<List<DocumentInstance>> GetByOrderAsync(int orderId);
        Task<List<DocumentInstance>> GetByCustomerCreditApplicationAsync(int creditApplicationId);
    }
}
