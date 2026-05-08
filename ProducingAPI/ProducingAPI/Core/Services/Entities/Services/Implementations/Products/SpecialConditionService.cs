using ProducingAPI.Core.Domain.DTOs.Entities.Products.SpecialCondition;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products
{
    public class SpecialConditionService(ISpecialConditionRepository specialConditionRepository) : ISpecialConditionService
    {
        private readonly ISpecialConditionRepository _specialConditionRepository = specialConditionRepository;

        public async Task<GetSpecialConditionDto> GetSpecialConditionByIdAsync(int specialConditionId)
        {
            var specialCondition = await _specialConditionRepository.GetByIdAsync(specialConditionId) ??
                throw new Exception("SpecialCondition not found");

            return new GetSpecialConditionDto
            {
                SpecialConditionId = specialCondition.SpecialConditionId,
                IsHazmat = specialCondition.IsHazmat,
                IsOdorSensitive = specialCondition.IsOdorSensitive,
                IsPerishable = specialCondition.IsPerishable
            };
        }

        public async Task<List<GetSpecialConditionDto>> GetAllSpecialConditionsAsync()
        {
            var specialConditions = await _specialConditionRepository.GetAllAsync();

            return [.. specialConditions.Select(sc => new GetSpecialConditionDto
            {
                SpecialConditionId = sc.SpecialConditionId,
                IsHazmat = sc.IsHazmat,
                IsOdorSensitive = sc.IsOdorSensitive,
                IsPerishable = sc.IsPerishable
            })];
        }

        public async Task<int> CreateSpecialConditionAsync(CreateSpecialConditionDto specialConditionDto)
        {
            var specialCondition = new SpecialCondition
            {
                IsHazmat = specialConditionDto.IsHazmat,
                IsOdorSensitive = specialConditionDto.IsOdorSensitive,
                IsPerishable = specialConditionDto.IsPerishable
            };

            await _specialConditionRepository.AddAsync(specialCondition);

            return specialCondition.SpecialConditionId;
        }

        public async Task UpdateSpecialConditionAsync(int specialConditionId, UpdateSpecialConditionDto specialConditionDto)
        {
            var specialCondition = await _specialConditionRepository.GetByIdAsync(specialConditionId) ??
                throw new Exception("SpecialCondition not found");

            specialCondition.IsHazmat = specialConditionDto.IsHazmat;
            specialCondition.IsOdorSensitive = specialConditionDto.IsOdorSensitive;
            specialCondition.IsPerishable = specialConditionDto.IsPerishable;

            await _specialConditionRepository.UpdateAsync(specialCondition);
        }

        public async Task DeleteSpecialConditionAsync(int specialConditionId)
        {
            await _specialConditionRepository.DeleteAsync(specialConditionId);
        }
    }
}
