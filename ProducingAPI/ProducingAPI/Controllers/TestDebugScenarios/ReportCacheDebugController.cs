using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Services.Caches.ReportDataSetCache;
using System.Data;

namespace ProducingAPI.Controllers.TestDebugScenarios
{
    [ApiController]
    [Route("api/debug/cache")]
    public class ReportCacheDebugController(IReportDataSetCache reportDataSetCache) : ControllerBase
    {
        private readonly IReportDataSetCache _reportDataSetCache = reportDataSetCache;

        [HttpPost("store")]
        public IActionResult Store(string userId)
        {
            // create a dummy table
            var table = new DataTable();
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Rows.Add(1, "Apple");
            table.Rows.Add(2, "Banana");

            var datasetId = _reportDataSetCache.Store(userId, table);
            return Ok(new { datasetId });
        }

        [HttpGet("get")]
        public IActionResult Get(string userId, Guid datasetId)
        {
            var found = _reportDataSetCache.TryGet(userId, datasetId, out var table);
            if (!found) return NotFound("Not found or expired.");

            var rows = table!.AsEnumerable()
                .Select(r => r.ItemArray)
                .ToList();

            return Ok(new { count = rows.Count, data = rows });
        }

        [HttpDelete("remove")]
        public IActionResult Remove(string userId, Guid datasetId)
        {
            _reportDataSetCache.Remove(userId, datasetId);
            return Ok("Removed.");
        }
    }
}
