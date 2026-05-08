using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.QtyUnit;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Metrics;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Metrics
{
    public class QtyUnitService(IQtyUnitRepository qtyUnitRepository) : IQtyUnitService
    {
        private readonly IQtyUnitRepository _qtyUnitRepository = qtyUnitRepository;

        public async Task<GetQtyUnitDto> GetQtyUnitByIdAsync(int qtyUnitId)
        {
            var qtyUnit = await _qtyUnitRepository.GetByIdAsync(qtyUnitId);

            return qtyUnit == null
                ? throw new Exception("QtyUnit not found")
                : new GetQtyUnitDto
                {
                    QtyUnitId = qtyUnit.QtyUnitId,
                    Key = qtyUnit.Key,
                    Value = qtyUnit.Value
                };
        }

        public async Task<List<GetQtyUnitDto>> GetAllQtyUnitsAsync()
        {
            var qtyUnits = await _qtyUnitRepository.GetAllAsync();

            return [.. qtyUnits.Select(q => new GetQtyUnitDto
            {
                QtyUnitId = q.QtyUnitId,
                Key = q.Key,
                Value = q.Value
            })];
        }

        public async Task<int> CreateQtyUnitAsync(CreateQtyUnitDto qtyUnitDto)
        {
            var qtyUnit = new QtyUnit
            {
                Key = qtyUnitDto.Key,
                Value = qtyUnitDto.Value
            };

            await _qtyUnitRepository.AddAsync(qtyUnit);

            return qtyUnit.QtyUnitId;
        }

        public async Task UpdateQtyUnitAsync(int qtyUnitId, UpdateQtyUnitDto qtyUnitDto)
        {
            var qtyUnit = await _qtyUnitRepository.GetByIdAsync(qtyUnitId) ??
                throw new Exception("QtyUnit not found");

            qtyUnit.Key = qtyUnitDto.Key;
            qtyUnit.Value = qtyUnitDto.Value;

            await _qtyUnitRepository.UpdateAsync(qtyUnit);
        }

        public async Task DeleteQtyUnitAsync(int qtyUnitId)
        {
            await _qtyUnitRepository.DeleteAsync(qtyUnitId);
        }
    }
}
