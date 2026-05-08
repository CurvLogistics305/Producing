using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using ProducingAPI.Core.Domain.DTOs.Entities.Load;
using ProducingAPI.Core.Services.Entities.Interfaces;
using ProducingAPI.Hubs;

namespace ProducingAPI.Controllers.Entity
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoadsController(ILoadService loadService,
        IHubContext<LoadHub> hubContext) : ControllerBase
    {
        private readonly ILoadService _loadService = loadService;
        private readonly IHubContext<LoadHub> _hubContext = hubContext;

        // GET: api/Loads/5
        [HttpGet("{loadId}")]
        public async Task<IActionResult> GetLoadById(string loadId)
        {
            var load = await _loadService.GetLoadByIdAsync(loadId);

            if (load == null)
                return NotFound();

            return Ok(load);
        }

        // GET: api/Loads
        [HttpGet]
        public async Task<IActionResult> GetAllLoads()
        {
            var loads = await _loadService.GetAllLoadsAsync();
            return Ok(loads);
        }

        // POST: api/Loads
        [HttpPost]
        public async Task<IActionResult> CreateLoad([FromBody] CreateLoadDto loadDto)
        {
            var createdLoadId = await _loadService.CreateLoadAsync(loadDto);
            //NOTE: E ndreq per Real Time kur vyn
            //await _hubContext.Clients.All.SendAsync("LoadCreated", load);
            return CreatedAtAction(nameof(GetLoadById), new { loadId = createdLoadId }, loadDto);
        }

        // PUT: api/Loads/5
        [HttpPut("{loadId}")]
        public async Task<IActionResult> UpdateLoad(string loadId, [FromBody] UpdateLoadDto loadDto)
        {
            await _loadService.UpdateLoadAsync(loadId, loadDto);
            return NoContent();
            //await _hubContext.Clients.All.SendAsync("LoadUpdated", load);
        }

        // DELETE: api/Loads/5
        [HttpDelete("{loadId}")]
        public async Task<IActionResult> DeleteLoad(string loadId)
        {
            await _loadService.DeleteLoadAsync(loadId);
            await _hubContext.Clients.All.SendAsync("LoadDeleted", loadId);
            return NoContent();
        }
    }
}