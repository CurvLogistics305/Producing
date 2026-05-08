using ProducingAPI.Core.Domain.DTOs.Product_.ProductDetail;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products
{
    public class ProductDetailService(
        IProductDetailRepository productDetailRepository,
        IProductService productService) : IProductDetailService
    {
        private readonly IProductDetailRepository _productDetailRepository = productDetailRepository;
        private readonly IProductService _productService = productService;

        // Get a specific ProductDetail by ProductDetailId
        public async Task<GetProductDetailDto> GetProductDetailByIdAsync(int productDetailId)
        {
            var productDetail = await _productDetailRepository.GetByIdAsync(productDetailId);
            return productDetail == null
                ? throw new Exception("ProductDetail not found")
                : new GetProductDetailDto
                {
                    ProductDetailId = productDetail.ProductDetailId,
                    DetailType = productDetail.DetailType,
                    Value = productDetail.Value,
                    StringValue = productDetail.StringValue,
                    LookUpValue = productDetail.LookUpValue,
                    ProductId = productDetail.ProductId
                };
        }

        // Get all ProductDetails by ProductId
        public async Task<List<GetProductDetailDto>> GetAllProductDetailsByProductIdAsync(int productId)
        {
            var productDetails = await _productDetailRepository.GetAllProductDetailsByProductIdAsync(productId);

            return productDetails.Select(pd => new GetProductDetailDto
            {
                ProductDetailId = pd.ProductDetailId,
                DetailType = pd.DetailType,
                Value = pd.Value,
                StringValue = pd.StringValue,
                LookUpValue = pd.LookUpValue,
                ProductId = pd.ProductId
            }).ToList();
        }

        // Create a new ProductDetail
        public async Task CreateProductDetailAsync(CreateProductDetailDto productDetailDto)
        {
            _ = await _productService.GetProductByIdAsync(productDetailDto.ProductId) ??
                throw new Exception("Product not found");

            var productDetail = new ProductDetail
            {
                DetailType = productDetailDto.DetailType,
                Value = productDetailDto.Value,
                StringValue = productDetailDto.StringValue,
                LookUpValue = productDetailDto.LookUpValue,
                ProductId = productDetailDto.ProductId
            };

            await _productDetailRepository.AddAsync(productDetail);
        }

        // Update an existing ProductDetail
        public async Task UpdateProductDetailAsync(int productDetailId, UpdateProductDetailDto productDetailDto)
        {
            var productDetail = await _productDetailRepository.GetByIdAsync(productDetailId) ??
                throw new Exception("ProductDetail not found");

            productDetail.DetailType = productDetailDto.DetailType;
            productDetail.Value = productDetailDto.Value;
            productDetail.StringValue = productDetailDto.StringValue;
            productDetail.LookUpValue = productDetailDto.LookUpValue;
            productDetail.ProductId = productDetailDto.ProductId;

            await _productDetailRepository.UpdateAsync(productDetail);
        }

        // Delete a ProductDetail by ProductDetailId
        public async Task DeleteProductDetailAsync(int productDetailId)
        {
            await _productDetailRepository.DeleteAsync(productDetailId);
        }
    }
}
