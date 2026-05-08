using ProducingAPI.Core.Domain.DTOs.Entities.Orders.FlexAttribute;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Orders.Flexes
{
    public interface IFlexAttributeService
    {
        Task<List<GetFlexAttributeDto>> GetAllFlexAttributesAsync();
        Task<GetFlexAttributeDto> GetFlexAttributeByIdAsync(int flexAttributeId);
        Task<int> CreateFlexAttributeAsync(CreateFlexAttributeDto flexAttributeDto);
        Task UpdateFlexAttributeAsync(int flexAttributeId, UpdateFlexAttributeDto flexAttributeDto);
        Task DeleteFlexAttributeAsync(int flexAttributeId);
    }
}
