using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Unit;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Metrics;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Metrics
{
    public class UnitService(IUnitRepository unitRepository) : IUnitService
    {
        private readonly IUnitRepository _unitRepository = unitRepository;

        public async Task<GetUnitDto> GetUnitByIdAsync(int unitId)
        {
            var unit = await _unitRepository.GetByIdAsync(unitId);

            return unit == null
                ? throw new Exception("Unit not found")
                : new GetUnitDto
                {
                    UnitId = unit.UnitId,
                    Key = unit.Key,
                    Value = unit.Value
                };
        }

        public async Task<List<GetUnitDto>> GetAllUnitsAsync()
        {
            var units = await _unitRepository.GetAllAsync();

            return [.. units.Select(u => new GetUnitDto
            {
                UnitId = u.UnitId,
                Key = u.Key,
                Value = u.Value
            })];
        }

        public async Task<int> CreateUnitAsync(CreateUnitDto unitDto)
        {
            var unit = new Unit
            {
                Key = unitDto.Key,
                Value = unitDto.Value
            };

            await _unitRepository.AddAsync(unit);

            return unit.UnitId;
        }

        public async Task UpdateUnitAsync(int unitId, UpdateUnitDto unitDto)
        {
            var unit = await _unitRepository.GetByIdAsync(unitId) ??
                throw new Exception("Unit not found");

            unit.Key = unitDto.Key;
            unit.Value = unitDto.Value;

            await _unitRepository.UpdateAsync(unit);
        }

        public async Task DeleteUnitAsync(int unitId)
        {
            await _unitRepository.DeleteAsync(unitId);
        }
    }
}
