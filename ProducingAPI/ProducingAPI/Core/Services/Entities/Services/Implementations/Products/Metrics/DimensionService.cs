using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Dimension;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Metrics;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Metrics
{
    public class DimensionService(IDimensionRepository dimensionRepository) : IDimensionService
    {
        private readonly IDimensionRepository _dimensionRepository = dimensionRepository;

        public async Task<GetDimensionDto> GetDimensionByIdAsync(int dimensionId)
        {
            var dimension = await _dimensionRepository.GetByIdAsync(dimensionId);

            return dimension == null
                ? throw new Exception("Dimension not found")
                : new GetDimensionDto
                {
                    DimensionId = dimension.DimensionId,
                    Length = dimension.Length,
                    Width = dimension.Width,
                    Height = dimension.Height,
                    Unit = dimension.Unit
                };
        }

        public async Task<List<GetDimensionDto>> GetAllDimensionsAsync()
        {
            var dimensions = await _dimensionRepository.GetAllAsync();
            return [.. dimensions.Select(d => new GetDimensionDto
            {
                DimensionId = d.DimensionId,
                Length = d.Length,
                Width = d.Width,
                Height = d.Height,
                Unit = d.Unit
            })];
        }

        public async Task<int> CreateDimensionAsync(CreateDimensionDto dimensionDto)
        {
            var dimension = new Dimension
            {
                Length = dimensionDto.Length,
                Width = dimensionDto.Width,
                Height = dimensionDto.Height,
                Unit = dimensionDto.Unit
            };

            await _dimensionRepository.AddAsync(dimension);

            return dimension.DimensionId;
        }

        public async Task UpdateDimensionAsync(int dimensionId, UpdateDimensionDto dimensionDto)
        {
            var dimension = await _dimensionRepository.GetByIdAsync(dimensionId) ??
                throw new Exception("Dimension not found");

            dimension.Length = dimensionDto.Length;
            dimension.Width = dimensionDto.Width;
            dimension.Height = dimensionDto.Height;
            dimension.Unit = dimensionDto.Unit;

            await _dimensionRepository.UpdateAsync(dimension);
        }

        public async Task DeleteDimensionAsync(int dimensionId)
        {
            await _dimensionRepository.DeleteAsync(dimensionId);
        }
    }
}
