namespace ProducingAPI.Core.Domain.DTOs.Entities.Tag
{
    public class GetTagDto
    {
        public int TagId { get; set; }
        public string TagName { get; set; }
        public string TagDescription { get; set; }
        public string Type { get; set; }
        public string Scope { get; set; }
        public bool IsEnabled { get; set; }
    }
}