using ProducingAPI.Core.Domain.DTOs.Entities.Products;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
//using ContactInfoEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation.ContactInfo;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Products
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        Task<List<Product>> SearchAsync(string query, int take = 5);
        Task<GetProductDto> GetProductDetailsAsync(int productId);
        Task<PaginatedResult<GetProductDto>> GetProductsPaginatedAsync(ProductQueryParameters parameters);
        // Additional methods specific to Product can be added here
        //            bool isNewContact,
        //ContactInfoEntity contactInfo,
        Task<int> AddProductWithRelatedEntitiesAsync(Product product);//,
        //Dimension dimension,
        //Value value
    }
}
