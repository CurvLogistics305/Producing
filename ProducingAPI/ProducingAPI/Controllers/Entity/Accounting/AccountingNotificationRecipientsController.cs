using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.NotificationRecipients;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Accounting;

namespace ProducingAPI.Controllers.Entity.Accounting
{
    [Route("api/accounting-notification-recipients")]
    [ApiController]
    public class AccountingNotificationRecipientsController(
        IAccountingNotificationRecipientService service) : ControllerBase
    {
        private readonly IAccountingNotificationRecipientService _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAccountingNotificationRecipientDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id }, new { id });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
