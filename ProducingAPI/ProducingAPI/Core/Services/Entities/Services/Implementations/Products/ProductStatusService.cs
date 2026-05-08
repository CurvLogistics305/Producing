using ProducingAPI.Core.Domain.DTOs.Entities.Products.ProductStatus;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Products;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Products
{
    public class ProductStatusService(IProductStatusRepository productStatusRepository) : IProductStatusService
    {
        private readonly IProductStatusRepository _productStatusRepository = productStatusRepository;

        public async Task<GetProductStatusDto> GetProductStatusByIdAsync(int productStatusId)
        {
            var productStatus = await _productStatusRepository.GetByIdAsync(productStatusId) ??
                throw new Exception("ProductStatus not found");

            return new GetProductStatusDto
            {
                ProductStatusId = productStatus.ProductStatusId,
                StatusName = productStatus.StatusName,
                Notes = productStatus.Notes
            };
        }

        public async Task<List<GetProductStatusDto>> GetAllProductStatusesAsync()
        {
            var productStatuses = await _productStatusRepository.GetAllAsync();

            return [.. productStatuses.Select(ps => new GetProductStatusDto
            {
                ProductStatusId = ps.ProductStatusId,
                StatusName = ps.StatusName,
                Notes = ps.Notes
            })];
        }

        public async Task<int> CreateProductStatusAsync(CreateProductStatusDto productStatusDto)
        {
            var productStatus = new ProductStatus
            {
                StatusName = productStatusDto.StatusName,
                Notes = productStatusDto.Notes
            };

            await _productStatusRepository.AddAsync(productStatus);

            return productStatus.ProductStatusId;
        }

        public async Task UpdateProductStatusAsync(int productStatusId, UpdateProductStatusDto productStatusDto)
        {
            var productStatus = await _productStatusRepository.GetByIdAsync(productStatusId) ??
                throw new Exception("ProductStatus not found");

            productStatus.StatusName = productStatusDto.StatusName;
            productStatus.Notes = productStatusDto.Notes;

            await _productStatusRepository.UpdateAsync(productStatus);
        }

        public async Task DeleteProductStatusAsync(int productStatusId)
        {
            await _productStatusRepository.DeleteAsync(productStatusId);
        }

        //Seeder
        //Seed default product statuses
        public async Task SeedDefaultProductStatusesAsync()
        {
            var requiredProductStatuses = new List<ProductStatus>
            {
                new ProductStatus { StatusName = "PS1" },
                new ProductStatus { StatusName = "PS2" },
                new ProductStatus { StatusName = "PS3" }
            };

            foreach (var s in requiredProductStatuses)
            {
                var exists = await _productStatusRepository.ExistsAsync(x => x.StatusName == s.StatusName);
                if (!exists)
                    await _productStatusRepository.AddAsync(s);
            }
        }
    }
}
