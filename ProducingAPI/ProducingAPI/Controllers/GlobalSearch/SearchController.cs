using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Services.GlobalSearch;

namespace ProducingAPI.Controllers.GlobalSearch
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController(IGlobalSearchService globalSearchService) : ControllerBase
    {
        private readonly IGlobalSearchService _globalSearchService = globalSearchService;

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string query)
        {
            var result = await _globalSearchService.SearchAsync(query);
            return Ok(result);
        }
    }
}
