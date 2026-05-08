namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.ProductAttribute
{
    public class GetProductAttributeDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int AttributeId { get; set; }
        public string AttributeName { get; set; }
    }
}
