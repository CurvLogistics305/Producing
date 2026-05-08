using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Attribute;
using ProducingAPI.Core.Domain.DTOs.Product_.Attribute;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;

namespace ProducingAPI.Controllers.Entity.Products
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttributesController : ControllerBase
    {
        private readonly IAttributeService _attributeService;

        public AttributesController(IAttributeService attributeService)
        {
            _attributeService = attributeService;
        }

        // GET: api/Attributes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Core.Domain.Entities.BusinessEntity.Products.Attribute>>> GetAttributes()
        {
            var attributes = await _attributeService.GetAllAttributesAsync();
            return Ok(attributes);
        }

        // GET: api/Attributes/5
        [HttpGet("{attributeId}")]
        public async Task<IActionResult> GetAttributeById(int attributeId)
        {
            var attribute = await _attributeService.GetAttributeByIdAsync(attributeId);

            if (attribute == null)
                return NotFound();

            return Ok(attribute);
        }

        // POST: api/Attributes
        [HttpPost]
        public async Task<IActionResult> CreateAttribute([FromBody] CreateAttributeDto attributeDto)
        {
            await _attributeService.CreateAttributeAsync(attributeDto);
            return CreatedAtAction(nameof(GetAttributeById), new { attributeId = attributeDto.Name }, attributeDto);
        }

        // PUT: api/Attributes/5
        [HttpPut("{attributeId}")]
        public async Task<IActionResult> UpdateAttribute(int attributeId, [FromBody] UpdateAttributeDto attributeDto)
        {
            await _attributeService.UpdateAttributeAsync(attributeId, attributeDto);
            return NoContent();
        }

        // DELETE: api/Attributes/5
        [HttpDelete("{attributeId}")]
        public async Task<IActionResult> DeleteAttribute(int attributeId)
        {
            await _attributeService.DeleteAttributeAsync(attributeId);
            return NoContent();
        }
    }
}
