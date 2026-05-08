namespace ProducingAPI.Core.Domain.DTOs.GlobalSearch
{
    public class GlobalSearchResultDto
    {
        public List<SearchItemDto> Customers { get; set; } = new();
        public List<SearchItemDto> Orders { get; set; } = new();
        public List<SearchItemDto> Carriers { get; set; } = new();
        public List<SearchItemDto> Products { get; set; } = new();
        public List<SearchItemDto> Contacts { get; set; } = new();
        public List<SearchItemDto> Documents { get; set; } = new();
    }
}
