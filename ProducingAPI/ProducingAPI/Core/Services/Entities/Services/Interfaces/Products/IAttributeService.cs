using ProducingAPI.Core.Domain.DTOs.Entities.Products.Attribute;
using ProducingAPI.Core.Domain.DTOs.Product_.Attribute;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products
{
    public interface IAttributeService
    {
        Task<GetAttributeDto> GetAttributeByIdAsync(int attributeId);
        Task<List<GetAttributeDto>> GetAllAttributesAsync();
        Task CreateAttributeAsync(CreateAttributeDto attributeDto);
        Task UpdateAttributeAsync(int attributeId, UpdateAttributeDto attributeDto);
        Task DeleteAttributeAsync(int attributeId);
    }
}
