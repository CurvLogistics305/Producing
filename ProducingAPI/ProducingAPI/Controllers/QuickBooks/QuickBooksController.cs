using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Requests.Tokens;
using ProducingAPI.Core.Domain.Entities.QuickBooks;
using ProducingAPI.Core.Services.QuickBooks;

namespace ProducingAPI.Controllers.QuickBooks
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuickBooksController(IQuickBooksService quickBooksService, IAntiforgery antiforgery, ILogger<QuickBooksController> logger) : ControllerBase
    {
        private readonly IQuickBooksService _quickBooksService = quickBooksService;
        private readonly IAntiforgery _antiforgery = antiforgery;
        private readonly ILogger<QuickBooksController> _logger = logger;

        [HttpGet("authorize-url")]
        public IActionResult GetAuthorizationUrl()
        {
            var csrfToken = _antiforgery.GetAndStoreTokens(HttpContext).RequestToken;
            var authorizationUrl = _quickBooksService.GetAuthorizationUrl(csrfToken);
            return Content(authorizationUrl, "text/plain");
        }

        [HttpGet("authorize")]
        public IActionResult Authorize()
        {
            var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
            var authorizationUrl = _quickBooksService.GetAuthorizationUrl(tokens.RequestToken);

            // Add logging to debug
            _logger.LogInformation($"CSRF Token: {tokens.RequestToken}");
            _logger.LogInformation($"Authorization URL: {authorizationUrl}");

            return Redirect(authorizationUrl);
        }

        [HttpGet("callback")]
        public async Task<IActionResult> Callback(string code, string realmId)
        {
            var (accessToken, refreshToken) = await _quickBooksService.GetTokensAsync(code);
            return Ok(new { accessToken, refreshToken, realmId });
        }

        [HttpGet("company-info")]
        public async Task<IActionResult> GetCompanyInfo(string realmId, string accessToken)
        {
            var companyInfo = await _quickBooksService.GetQuickBooksDataAsync<QuickBooksResponse>(realmId, accessToken, "companyinfo/" + realmId);
            return Ok(companyInfo);
        }

        //[HttpGet("invoices")]
        //public async Task<IActionResult> GetInvoices(string realmId, string accessToken)
        //{
        //    var invoices = await _quickBooksService.GetQuickBooksDataAsync<List<Invoice>>(realmId, accessToken, "invoice");
        //    return Ok(invoices);
        //}

        //[HttpGet("customers")]
        //public async Task<IActionResult> GetCustomers(string realmId, string accessToken)
        //{
        //    var customers = await _quickBooksService.GetQuickBooksDataAsync<List<Customer>>(realmId, accessToken, "customer");
        //    return Ok(customers);
        //}

        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers(string realmId, string accessToken)
        {
            try
            {
                var endpoint = "query?query=SELECT * FROM Customer";
                _logger.LogInformation($"Fetching customers for RealmId: {realmId} with AccessToken: {accessToken}");
                var response = await _quickBooksService.GetQuickBooksDataAsync<QuickBooksCustomerResponse>(realmId, accessToken, endpoint);
                return Ok(response.QueryResponse.Customers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching customers");
                return StatusCode(500, "An error occurred while fetching customers");
            }
        }

        [HttpGet("invoices")]
        public async Task<IActionResult> GetInvoices(string realmId, string accessToken)
        {
            try
            {
                var endpoint = "query?query=SELECT * FROM Invoice";
                _logger.LogInformation($"Fetching invoices for RealmId: {realmId} with AccessToken: {accessToken}");
                var response = await _quickBooksService.GetQuickBooksDataAsync<QuickBooksInvoiceResponse>(realmId, accessToken, endpoint);
                return Ok(response.QueryResponse.Invoices);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoices");
                return StatusCode(500, "An error occurred while fetching invoices");
            }
        }

        [HttpGet("payments")]
        public async Task<IActionResult> GetPayments(string realmId, string accessToken)
        {
            try
            {
                var endpoint = "query?query=SELECT * FROM Payment";
                _logger.LogInformation($"Fetching payments for RealmId: {realmId} with AccessToken: {accessToken}");
                var response = await _quickBooksService.GetQuickBooksDataAsync<QuickBooksPaymentResponse>(realmId, accessToken, endpoint);
                return Ok(response.QueryResponse.Payments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payments");
                return StatusCode(500, "An error occurred while fetching payments");
            }
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            var newAccessToken = await _quickBooksService.RefreshTokenAsync(request.RefreshToken);
            return Ok(new { accessToken = newAccessToken });
        }

        [HttpGet("validate-token")]
        public async Task<IActionResult> ValidateToken(string accessToken)
        {
            var isValid = await _quickBooksService.ValidateTokenAsync(accessToken);
            return Ok(new { valid = isValid });
        }

        //[HttpPost("refresh-token")]
        //public async Task<IActionResult> RefreshToken(string refreshToken)
        //{
        //    try
        //    {
        //        var newAccessToken = await _quickBooksService.RefreshTokenAsync(refreshToken);

        //        // Log new access token for debugging
        //        _logger.LogInformation($"New Access Token: {newAccessToken}");

        //        // Update the stored access token in the database
        //        // Example: Update tokens in the database
        //        // await _tokenService.UpdateAccessTokenAsync(userId, newAccessToken);

        //        return Ok(new { accessToken = newAccessToken });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error refreshing QuickBooks token");
        //        return StatusCode(500, "An error occurred while refreshing QuickBooks token");
        //    }
        //}

    }
}
