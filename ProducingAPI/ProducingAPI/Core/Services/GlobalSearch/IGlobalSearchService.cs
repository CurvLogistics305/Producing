using ProducingAPI.Core.Domain.DTOs.GlobalSearch;

namespace ProducingAPI.Core.Services.GlobalSearch
{
    public interface IGlobalSearchService
    {
        Task<GlobalSearchResultDto> SearchAsync(string query);
    }
}
