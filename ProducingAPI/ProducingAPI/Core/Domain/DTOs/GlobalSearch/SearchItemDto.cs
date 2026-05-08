namespace ProducingAPI.Core.Domain.DTOs.GlobalSearch
{
    public class SearchItemDto
    {
        public int Id { get; set; }

        public string Label { get; set; } = default!;
        public string? SubLabel { get; set; }

        public string Type { get; set; } = default!; // "Customer", "Order", etc.

        public string Route { get; set; } = default!;
    }
}
