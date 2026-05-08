using ProducingAPI.Core.Domain.DTOs.Entities.Products.ShelfLife;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products
{
    public class ShelfLifeService(IShelfLifeRepository shelfLifeRepository) : IShelfLifeService
    {
        private readonly IShelfLifeRepository _shelfLifeRepository = shelfLifeRepository;

        public async Task<GetShelfLifeDto> GetShelfLifeByIdAsync(int shelfLifeId)
        {
            var shelfLife = await _shelfLifeRepository.GetByIdAsync(shelfLifeId) ??
                throw new Exception("ShelfLife not found");

            return new GetShelfLifeDto
            {
                ShelfLifeId = shelfLife.ShelfLifeId,
                Value = shelfLife.Value,
                ShelfLifeType = shelfLife.ShelfLifeType
            };
        }

        public async Task<List<GetShelfLifeDto>> GetAllShelfLivesAsync()
        {
            var shelfLives = await _shelfLifeRepository.GetAllAsync();

            return [.. shelfLives.Select(sl => new GetShelfLifeDto
            {
                ShelfLifeId = sl.ShelfLifeId,
                Value = sl.Value,
                ShelfLifeType = sl.ShelfLifeType
            })];
        }

        public async Task<int> CreateShelfLifeAsync(CreateShelfLifeDto shelfLifeDto)
        {
            var shelfLife = new ShelfLife
            {
                Value = shelfLifeDto.Value,
                ShelfLifeType = shelfLifeDto.ShelfLifeType
            };

            await _shelfLifeRepository.AddAsync(shelfLife);

            return shelfLife.ShelfLifeId;
        }

        public async Task UpdateShelfLifeAsync(int shelfLifeId, UpdateShelfLifeDto shelfLifeDto)
        {
            var shelfLife = await _shelfLifeRepository.GetByIdAsync(shelfLifeId) ??
                throw new Exception("ShelfLife not found");

            shelfLife.Value = shelfLifeDto.Value;
            shelfLife.ShelfLifeType = shelfLifeDto.ShelfLifeType;

            await _shelfLifeRepository.UpdateAsync(shelfLife);
        }

        public async Task DeleteShelfLifeAsync(int shelfLifeId)
        {
            await _shelfLifeRepository.DeleteAsync(shelfLifeId);
        }
    }
}
