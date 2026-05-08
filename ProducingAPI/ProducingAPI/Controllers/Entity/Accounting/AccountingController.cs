using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports.Reports;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Receivables;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.SalesPeople;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.QueryParameters;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Accounting;

namespace ProducingAPI.Controllers.Entity.Accounting
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountingController(IAccountingService accountingService) : ControllerBase
    {
        private readonly IAccountingService _accountingService = accountingService;

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var data = await _accountingService.GetDashboardAsync();
            return Ok(data);
        }

        //[HttpGet("payables")]
        //public async Task<IActionResult> GetPayables()
        //{
        //    var result = await _accountingService.GetPayablesAsync();
        //    return Ok(result);
        //}

        [HttpGet("aging/ar")]
        public async Task<IActionResult> GetArAging([FromQuery] AgingQueryParameters parameters)
        {
            var result = await _accountingService.GetArAgingPaginatedAsync(parameters);
            return Ok(result);
        }

        [HttpGet("aging/ap")]
        public async Task<IActionResult> GetApAging([FromQuery] AgingQueryParameters parameters)
        {
            var result = await _accountingService.GetApAgingAsync(parameters);
            return Ok(result);
        }
        //[HttpGet("aging/detailed")]
        //public async Task<IActionResult> GetDetailedAging()
        //{
        //    var result = await _accountingService.GetDetailedAgingAsync();
        //    return Ok(result);
        //}

        [HttpGet("commissions")]
        public async Task<IActionResult> GetCommissions()
        {
            var result = await _accountingService.GetCommissionsAsync();
            return Ok(result);
        }

        [HttpGet("vendor-payables")]
        public async Task<IActionResult> GetVendorPayables()
        {
            var result = await _accountingService.GetVendorPayablesAsync();
            return Ok(result);
        }

        [HttpGet("receivables")]
        public async Task<IActionResult> GetReceivables()
        {
            var result = await _accountingService.GetReceivablesAsync();
            return Ok(result);
        }

        [HttpPatch("payables/row/{orderProductId}")]
        public async Task<IActionResult> UpdatePayableRow(int orderProductId, [FromBody] UpdatePayableRowDto dto)
        {
            await _accountingService.UpdatePayableRowAsync(orderProductId, dto);
            return NoContent();
        }

        [HttpPost("payables/batch")]
        public async Task<IActionResult> BatchPayVendor([FromBody] BatchPayVendorDto dto)
        {
            await _accountingService.BatchPayVendorAsync(dto);
            return NoContent();
        }

        [HttpPatch("receivables/{orderId}")]
        public async Task<IActionResult> UpdateReceivableRow(int orderId, [FromBody] UpdateReceivableRowDto dto)
        {
            await _accountingService.UpdateReceivableRowAsync(orderId, dto);
            return NoContent();
        }

        [HttpPost("receivables/batch")]
        public async Task<IActionResult> BatchReceiveCustomer([FromBody] BatchReceiveCustomerDto dto)
        {
            await _accountingService.BatchReceiveCustomerAsync(dto);
            return NoContent();
        }

        [HttpGet("financial-reports")]
        public async Task<IActionResult> GetFinancialReport([FromQuery] FinancialQueryParameters parameters)
        {
            var result = await _accountingService.GetFinancialReportAsync(parameters);
            return Ok(result);
        }

        [HttpGet("sales-people/{userId}/summary")]
        public async Task<IActionResult> GetSalesPersonSummary(string userId, [FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo)
        {
            var result = await _accountingService.GetSalesPersonSummaryAsync(userId, dateFrom, dateTo);
            return Ok(result);
        }

        [HttpGet("sales-people/{userId}/orders")]
        public async Task<IActionResult> GetSalesPersonOrders(string userId, [FromQuery] SalesPersonOrderQueryParameters p)
        {
            p.UserId = userId;
            var result = await _accountingService.GetSalesPersonOrdersAsync(p);
            return Ok(result);
        }

        [HttpGet("sales-people/team-stats")]
        public async Task<IActionResult> GetSalesPersonTeamStats()
        {
            var result = await _accountingService.GetSalesPersonTeamStatsAsync();
            return Ok(result);
        }

        [HttpPost("aging/generate-shipper-confirmation")]
        public async Task<IActionResult> GenerateShipperConfirmation([FromBody] GenerateShipperConfirmationDto dto)
        {
            try
            {
                var result = await _accountingService.GenerateShipperConfirmationForVendorAsync(
                    dto.OrderId, dto.VendorCustomerId, dto.UserId);
                return CreatedAtAction(null, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("aging/send-shipper-confirmation")]
        public async Task<IActionResult> SendShipperConfirmationEmail([FromBody] SendShipperConfirmationEmailDto dto)
        {
            if (dto.ToEmails == null || dto.ToEmails.Count == 0)
                return BadRequest(new { message = "At least one recipient email is required." });

            try
            {
                await _accountingService.SendShipperConfirmationEmailAsync(dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
