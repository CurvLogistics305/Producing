using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;

namespace ProducingAPI.Controllers.Entity.ContactInfo
{        
    //GET ALL is not present intentionally.
    [Route("api/[controller]")]
    [ApiController]
    public class AddressesController(IAddressService addressService) : ControllerBase
    {
        private readonly IAddressService _addressService = addressService;

        [HttpGet("{addressId}")]
        public async Task<IActionResult> GetAddressById(int addressId)
        {
            var address = await _addressService.GetAddressByIdAsync(addressId);

            if (address == null)
                return NotFound();

            return Ok(address);
        }

        //[HttpPost]
        //public async Task<IActionResult> CreateAddress([FromBody] CreateAddressDto addressDto)
        //{
        //    var createdAddressId = await _addressService.CreateAddressAsync(addressDto);
        //    return CreatedAtAction(nameof(GetAddressById), new { addressId = createdAddressId}, addressDto);
        //}
        [HttpPost]
        public async Task<IActionResult> CreateAddress([FromBody] CreateAddressDto addressDto)
        {
            var createdAddressId = await _addressService.CreateAddressAsync(addressDto);

            // Fetch the created address
            var createdAddress = await _addressService.GetAddressByIdAsync(createdAddressId);

            if (createdAddress == null)
                return NotFound("Created address not found.");

            return CreatedAtAction(nameof(GetAddressById), new { addressId = createdAddressId }, createdAddress);
        }

        [HttpPut("{addressId}")]
        public async Task<IActionResult> UpdateAddress(int addressId, [FromBody] UpdateAddressDto addressDto)
        {
            await _addressService.UpdateAddressAsync(addressId, addressDto);
            return NoContent();
        }

        [HttpDelete("{addressId}")]
        public async Task<IActionResult> DeleteAddress(int addressId)
        {
            await _addressService.DeleteAddressAsync(addressId);
            return NoContent();
        }

        [HttpGet("by-contact-info/{contactInfoId}")]
        public async Task<IActionResult> GetAddressesByContactInfoId(int contactInfoId)
        {
            var addresses = await _addressService.GetAddressesByContactInfoIdAsync(contactInfoId);

            if (addresses == null || addresses.Count == 0)
                return Ok(new List<GetAddressDto>());
            //return NotFound();

            return Ok(addresses);
        }
    }
}