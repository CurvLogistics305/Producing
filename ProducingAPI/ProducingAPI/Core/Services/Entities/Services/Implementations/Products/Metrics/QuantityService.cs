using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Quantity;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Metrics;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Metrics
{
    public class QuantityService(IQuantityRepository quantityRepository) : IQuantityService
    {
        private readonly IQuantityRepository _quantityRepository = quantityRepository;

        public async Task<GetQuantityDto> GetQuantityByIdAsync(int quantityId)
        {
            var quantity = await _quantityRepository.GetByIdAsync(quantityId);

            return quantity == null
                ? throw new Exception("Quantity not found")
                : new GetQuantityDto
                {
                    QuantityId = quantity.QuantityId,
                    Amount = quantity.Amount,
                    Unit = quantity.Unit
                };
        }

        public async Task<List<GetQuantityDto>> GetAllQuantitiesAsync()
        {
            var quantities = await _quantityRepository.GetAllAsync();

            return [.. quantities.Select(q => new GetQuantityDto
            {
                QuantityId = q.QuantityId,
                Amount = q.Amount,
                Unit = q.Unit
            })];
        }

        public async Task<int> CreateQuantityAsync(CreateQuantityDto quantityDto)
        {
            var quantity = new Quantity
            {
                Amount = quantityDto.Amount,
                Unit = quantityDto.Unit
            };

            await _quantityRepository.AddAsync(quantity);

            return quantity.QuantityId;
        }

        public async Task UpdateQuantityAsync(int quantityId, UpdateQuantityDto quantityDto)
        {
            var quantity = await _quantityRepository.GetByIdAsync(quantityId) ??
                throw new Exception("Quantity not found");

            quantity.Amount = quantityDto.Amount;
            quantity.Unit = quantityDto.Unit;

            await _quantityRepository.UpdateAsync(quantity);
        }

        public async Task DeleteQuantityAsync(int quantityId)
        {
            await _quantityRepository.DeleteAsync(quantityId);
        }
    }
}
