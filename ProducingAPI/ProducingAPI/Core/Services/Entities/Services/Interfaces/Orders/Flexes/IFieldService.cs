using ProducingAPI.Core.Domain.DTOs.Entities.Orders.FlexAttribute.Field;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Orders.Flexes
{
    public interface IFieldService
    {
        Task<List<GetFieldDto>> GetAllFieldsAsync();
        Task<GetFieldDto> GetFieldByIdAsync(int fieldId);
        Task<int> CreateFieldAsync(CreateFieldDto fieldDto);
        Task UpdateFieldAsync(int fieldId, UpdateFieldDto fieldDto);
        Task DeleteFieldAsync(int fieldId);
    }
}
