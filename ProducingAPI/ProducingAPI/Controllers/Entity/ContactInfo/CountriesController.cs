using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Country;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;

namespace ProducingAPI.Controllers.Entity.ContactInfo
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController(ICountryService countryService) : ControllerBase
    {
        private readonly ICountryService _countryService = countryService;

        [HttpGet("{countryId}")]
        public async Task<IActionResult> GetCountryById(int countryId)
        {
            var country = await _countryService.GetCountryByIdAsync(countryId);

            if (country == null)
                return NotFound();

            return Ok(country);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCountries()
        {
            var countries = await _countryService.GetAllCountriesAsync();
            return Ok(countries ?? []);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCountry([FromBody] CreateCountryDto countryDto)
        {
            var createdCountryId = await _countryService.CreateCountryAsync(countryDto);
            return CreatedAtAction(nameof(GetCountryById), new { countryId = createdCountryId }, countryDto);
        }

        [HttpPut("{countryId}")]
        public async Task<IActionResult> UpdateCountry(int countryId, [FromBody] UpdateCountryDto countryDto)
        {
            await _countryService.UpdateCountryAsync(countryId, countryDto);
            return NoContent();
        }

        [HttpDelete("{countryId}")]
        public async Task<IActionResult> DeleteCountry(int countryId)
        {
            await _countryService.DeleteCountryAsync(countryId);
            return NoContent();
        }

        [HttpPost("by-ids")]
        public async Task<IActionResult> GetCountriesByIds([FromBody] List<int> countryIds)
        {
            if (countryIds == null || countryIds.Count == 0)
                return BadRequest("IDs cannot be null or empty.");

            var countries = await _countryService.GetCountriesByIdsAsync(countryIds);
            return Ok(countries);
        }
    }
}
