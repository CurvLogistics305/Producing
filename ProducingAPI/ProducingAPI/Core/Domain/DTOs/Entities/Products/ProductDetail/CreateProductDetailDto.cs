namespace ProducingAPI.Core.Domain.DTOs.Product_.ProductDetail
{
    public class CreateProductDetailDto
    {
        public string DetailType { get; set; }

        public string Value { get; set; }
        public string StringValue { get; set; }
        public string LookUpValue { get; set; }

        public int ProductId { get; set; }
    }
}
