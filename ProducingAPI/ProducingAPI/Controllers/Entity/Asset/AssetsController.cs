using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Asset;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset;

namespace ProducingAPI.Controllers.Entity.Asset
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetService _assetService;

        public AssetsController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAssets()
        {
            var assets = await _assetService.GetAllAssetsAsync();
            return Ok(assets);
        }

        [HttpGet("{assetId}")]
        public async Task<IActionResult> GetAssetById(int assetId)
        {
            var asset = await _assetService.GetAssetByIdAsync(assetId);
            return Ok(asset);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsset([FromBody] CreateAssetDto assetDto)
        {
            var createdAssetId = await _assetService.CreateAssetAsync(assetDto);
            return CreatedAtAction(nameof(GetAssetById), new { assetId = createdAssetId }, assetDto);
        }

        [HttpPut("{assetId}")]
        public async Task<IActionResult> UpdateAsset(int assetId, [FromBody] UpdateAssetDto assetDto)
        {
            await _assetService.UpdateAssetAsync(assetId, assetDto);
            return NoContent();
        }

        [HttpDelete("{assetId}")]
        public async Task<IActionResult> DeleteAsset(int assetId)
        {
            await _assetService.DeleteAssetAsync(assetId);
            return NoContent();
        }
    }
}
