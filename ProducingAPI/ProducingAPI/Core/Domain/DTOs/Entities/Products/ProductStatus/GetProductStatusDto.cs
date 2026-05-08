namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.ProductStatus
{
    public class GetProductStatusDto
    {
        public int ProductStatusId { get; set; }
        public string StatusName { get; set; }
        public string Notes { get; set; }
    }
}
