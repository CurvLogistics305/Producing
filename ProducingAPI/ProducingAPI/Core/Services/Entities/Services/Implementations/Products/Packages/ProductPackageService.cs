using ProducingAPI.Core.Domain.DTOs.Entities.Products.Package.ProductPackage;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Packages
{
    public class ProductPackageService(
        IProductPackageRepository productPackageRepository,
        IProductService productService,
        IPackageService packageService) : IProductPackageService
    {
        private readonly IProductPackageRepository _productPackageRepository = productPackageRepository;
        private readonly IProductService _productService = productService;
        private readonly IPackageService _packageService = packageService;

        public async Task<GetProductPackageDto> GetProductPackageAsync(int productId, int packageId)
        {
            var productPackage = await _productPackageRepository.GetProductPackageAsync(productId, packageId) ??
                throw new Exception("Product-Package relationship not found");

            return new GetProductPackageDto
            {
                ProductId = productPackage.ProductId,
                PackageId = productPackage.PackageId
            };
        }

        public async Task<List<GetProductPackageDto>> GetAllProductPackagesAsync()
        {
            var productPackages = await _productPackageRepository.GetAllProductPackagesAsync();

            return productPackages.Select(pp => new GetProductPackageDto
            {
                ProductId = pp.ProductId,
                PackageId = pp.PackageId
            }).ToList();
        }

        public async Task<List<int>> GetProductsByPackageIdAsync(int packageId)
        {
            var productPackages = await _productPackageRepository.GetProductsByPackageIdAsync(packageId);
            return productPackages.Select(pp => pp.ProductId).ToList();
        }

        public async Task<List<int>> GetPackagesByProductIdAsync(int productId)
        {
            var productPackages = await _productPackageRepository.GetPackagesByProductIdAsync(productId);
            return productPackages.Select(pp => pp.PackageId).ToList();
        }

        public async Task CreateProductPackageAsync(CreateProductPackageDto productPackageDto)
        {
            var product = await _productService.GetProductByIdAsync(productPackageDto.ProductId);
            var package = await _packageService.GetPackageByIdAsync(productPackageDto.PackageId);

            if (product == null || package == null)
                throw new Exception("Product or Package not found");

            var productPackage = new ProductPackage
            {
                ProductId = productPackageDto.ProductId,
                PackageId = productPackageDto.PackageId
            };

            await _productPackageRepository.CreateProductPackageAsync(productPackage);
        }

        public async Task DeleteProductPackageAsync(int productId, int packageId)
        {
            await _productPackageRepository.DeleteProductPackageAsync(productId, packageId);
        }
    }
}
