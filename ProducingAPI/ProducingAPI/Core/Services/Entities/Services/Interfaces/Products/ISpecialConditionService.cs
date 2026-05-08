using ProducingAPI.Core.Domain.DTOs.Entities.Products.SpecialCondition;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products
{
    public interface ISpecialConditionService
    {
        Task<int> CreateSpecialConditionAsync(CreateSpecialConditionDto specialConditionDto);
        Task DeleteSpecialConditionAsync(int specialConditionId);
        Task<List<GetSpecialConditionDto>> GetAllSpecialConditionsAsync();
        Task<GetSpecialConditionDto> GetSpecialConditionByIdAsync(int specialConditionId);
        Task UpdateSpecialConditionAsync(int specialConditionId, UpdateSpecialConditionDto specialConditionDto);
    }
}
