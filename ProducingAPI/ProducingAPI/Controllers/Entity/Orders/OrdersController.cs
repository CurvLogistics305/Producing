using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.FileJacket.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.FileJacket.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.Invoice.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.Invoice.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.Passing.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.Passing.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.DTOs;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatusHistory;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderSummary;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.QueryParameters;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Counters;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;
using ProducingAPI.Hubs;

namespace ProducingAPI.Controllers.Entity.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(IOrderService orderService,
        IOrderStatusHistoryService orderStatusHistoryService,
        ICounterService counterService,

        IBillOfLadingDataBuilder billOfLadingDataBuilder,
        IInvoiceDataBuilder invoiceDataBuilder,
        IPassingDocumentDataBuilder passingDataBuilder,
        IShipperConfirmationDataBuilder shipperConfirmationDataBuilder,
        ITruckManifestDataBuilder truckManifestDataBuilder,
        IBuyerConfirmationDataBuilder buyerConfirmationDataBuilder,
        IDeliveryConfirmationDataBuilder deliveryConfirmationDataBuilder,
        ICanadianConfirmationDataBuilder canadianConfirmationDataBuilder,
        IFileJacketDataBuilder fileJacketDataBuilder,

        IHubContext<OrderHub> hubContext) : ControllerBase
    {
        private readonly IOrderService _orderService = orderService;
        private readonly IOrderStatusHistoryService _orderStatusHistoryService = orderStatusHistoryService;
        private readonly ICounterService _counterService = counterService;

        private readonly IBillOfLadingDataBuilder _billOfLadingDataBuilder = billOfLadingDataBuilder;
        private readonly IInvoiceDataBuilder _invoiceDataBuilder = invoiceDataBuilder;
        private readonly IPassingDocumentDataBuilder _passingDataBuilder = passingDataBuilder;
        private readonly IShipperConfirmationDataBuilder _shipperConfirmationDataBuilder = shipperConfirmationDataBuilder;
        private readonly ITruckManifestDataBuilder _truckManifestDataBuilder = truckManifestDataBuilder;
        private readonly IBuyerConfirmationDataBuilder _buyerConfirmationDataBuilder = buyerConfirmationDataBuilder;
        private readonly IDeliveryConfirmationDataBuilder _deliveryConfirmationDataBuilder = deliveryConfirmationDataBuilder;
        private readonly ICanadianConfirmationDataBuilder _canadianConfirmationDataBuilder = canadianConfirmationDataBuilder;
        private readonly IFileJacketDataBuilder _fileJacketDataBuilder = fileJacketDataBuilder;

        private readonly IHubContext<OrderHub> _hubContext = hubContext;

        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedOrders([FromQuery] OrderQueryParameters parameters)
        {
            var result = await _orderService.GetOrdersPaginatedAsync(parameters);
            return Ok(result);
        }

        //NOTE: ignore for now because we switched to getting paged which is better
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }

        // GET: api/Orders/5
        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderById(int orderId)
        {
            try
            {
                var order = await _orderService.GetOrderByIdAsync(orderId);
                return Ok(order);
            }
            catch (Exception ex)
            {
                return NotFound(new { ex.Message });
            }
        }

        //IGNORE
        // PUT: api/Orders/5
        //[HttpPut("{orderId}")]
        //public async Task<IActionResult> UpdateOrder(int orderId, [FromBody] UpdateOrderDto orderDto)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    try
        //    {
        //        await _orderService.UpdateOrderAsync(orderId, orderDto);
        //        await _hubContext.Clients.All.SendAsync("OrderUpdated", orderDto);
        //        return NoContent();
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception (optional)
        //        return BadRequest(new { ex.Message });
        //    }
        //}

        //NOTE: CORRECT EDIT METHOD IGNORE THE ABOVE
        [HttpPut("edit-complete/{orderId}")]
        public async Task<IActionResult> UpdateCompleteOrder(
            int orderId,
            [FromBody] UpdateCompleteOrderDto dto)
        {
            await _orderService.UpdateCompleteOrderAsync(orderId, dto);

            return NoContent();
        }

        [HttpPut("{orderId}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromBody] UpdateOrderStatusRequestDto dto)
        {
            try
            {
                await _orderService.UpdateOrderStatusAsync(orderId, dto.NewStatusId, dto.UpdatedByUserId, dto.Comment);
                await _hubContext.Clients.All.SendAsync("OrderStatusUpdated", orderId, dto.UpdatedByUserId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message
                });
            }
        }

        // DELETE: api/Orders/5 — voids the order rather than removing it
        [HttpDelete("{orderId}")]
        public async Task<IActionResult> DeleteOrder(int orderId)
        {
            try
            {
                var userId = User.FindFirst("uid")?.Value ?? string.Empty;
                await _orderService.DeleteOrderAsync(orderId, userId);
                await _hubContext.Clients.All.SendAsync("OrderDeleted", orderId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        [HttpGet("by-customerId/{customerId}")]
        public async Task<IActionResult> GetOrdersByCustomerId(int customerId)
        {
            var orders = await _orderService.GetOrdersByCustomerIdAsync(customerId);

            if (orders == null || orders.Count == 0)
                return Ok(new List<GetOrderDto>());

            return Ok(orders);
        }

        [HttpPost("CreateCompleteOrder")]
        public async Task<IActionResult> CreateCompleteOrder([FromBody] CreateCompleteOrderDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdOrderId = await _orderService.CreateCompleteOrderAsync(dto);
                var createdOrder = await _orderService.GetOrderByIdAsync(createdOrderId);

                if (createdOrder == null)
                    return NotFound("Created Order not found.");

                // 🔔 SignalR notification
                await _hubContext.Clients.All.SendAsync("OrderCreated", new
                {
                    createdOrder.OrderId,
                    createdOrder.CustomId
                });

                //_orderStatusHistoryService.CreateOrderStatusHistoryAsync(new Core.Domain.DTOs.Entities.Orders.OrderStatusHistory.CreateOrderStatusHistoryDto
                //{
                //    OrderId = createdOrderId,
                //    OrderStatusId = createdOrder.OrderStatusId,
                //    UpdatedByUserId = createdOrder.AuthorId
                //});

                return CreatedAtAction(nameof(GetOrderById), new { orderId = createdOrderId }, createdOrder);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("by-status/{statusId}")]
        public async Task<IActionResult> GetOrdersByStatus(int statusId)
        {
            var orders = await _orderService.GetOrdersByStatusAsync(statusId);
            return Ok(orders);
        }

        [HttpGet("posted")]
        public async Task<IActionResult> GetPostedOrders([FromQuery] OrderQueryParameters parameters)
        {
            parameters.OrderStatusId = 6; // Posted
            var result = await _orderService.GetOrdersPaginatedAsync(parameters);
            return Ok(result);
        }

        //Accounting Oriented

        //Navigator
        [HttpGet("navigator/by-po/{po}")]
        public async Task<ActionResult<OrderNavigationResponse>> GetByPO(int po)
        {
            var result = await _orderService.GetNavigationForPOAsync(po);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("po/peek")]
        public async Task<ActionResult<int>> PeekNextPO()
        {
            var nextPo = await _counterService.PeekCurrentPOAsync();
            return Ok(nextPo);
        }

        [HttpGet("navigator/next-from/{po}")]
        public async Task<ActionResult<OrderNavigationResponse>> GetNextFrom(int po)
        {
            var result = await _orderService.GetNextFromPOAsync(po);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("navigator/previous-from/{po}")]
        public async Task<ActionResult<OrderNavigationResponse>> GetPreviousFrom(int po)
        {
            var result = await _orderService.GetPreviousFromPOAsync(po);
            if (result == null) return NotFound();
            return Ok(result);
        }

        //LEGACY Navigator
        [HttpGet("legacy-navigator/by-legacyPo/{legacyPo}")]
        public async Task<ActionResult<OrderNavigationResponse>> GetByLegacyPO(int legacyPo, [FromQuery] string? scopedUserId = null)
        {
            var result = await _orderService.GetNavigationForLegacyPOAsync(legacyPo, scopedUserId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("legacy-po/{legacyPo}/availability")]
        public async Task<ActionResult<LegacyPoAvailabilityDto>> CheckLegacyPoAvailability(int legacyPo)
        {
            if (legacyPo <= 0)
                return BadRequest(new { message = "Legacy PO must be greater than zero." });

            var result = await _orderService.CheckLegacyPoAvailabilityAsync(legacyPo);
            return Ok(result);
        }

        [HttpGet("legacy-navigator/next-from/{legacyPo}")]
        public async Task<ActionResult<OrderNavigationResponse>> GetNextFromLegacyPo(int legacyPo, [FromQuery] string? scopedUserId = null)
        {
            var result = await _orderService.GetNextFromLegacyPOAsync(legacyPo, scopedUserId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("legacy-navigator/previous-from/{legacyPo}")]
        public async Task<ActionResult<OrderNavigationResponse>> GetPreviousFromLegacyPo(int legacyPo, [FromQuery] string? scopedUserId = null)
        {
            var result = await _orderService.GetPreviousFromLegacyPOAsync(legacyPo, scopedUserId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("legacy-navigator/max")]
        public async Task<ActionResult<int>> GetMaxLegacyPO([FromQuery] string? scopedUserId = null)
        {
            var max = await _orderService.GetMaxLegacyPOAsync(scopedUserId);
            return Ok(max);
        }

        [HttpGet("legacy-navigator/min")]
        public async Task<ActionResult<int>> GetMinLegacyPO([FromQuery] string? scopedUserId = null)
        {
            var min = await _orderService.GetMinLegacyPOAsync(scopedUserId);
            return Ok(min);
        }

        //Documentation
        [HttpGet("{orderId}/bol-data")]
        public async Task<BillOfLadingTemplateDataDto> GetBolData(int orderId)
        {
            return await _billOfLadingDataBuilder.BuildAsync(orderId);
        }

        [HttpGet("{orderId}/invoice-data")]
        public async Task<InvoiceTemplateDataDto> GetInvoiceData(int orderId)
        {
            return await _invoiceDataBuilder.BuildAsync(orderId);
        }

        [HttpGet("{orderId}/passing-data")]
        public async Task<PassingTemplateDataDto> GetPassingData(int orderId)
        {
            return await _passingDataBuilder.BuildAsync(orderId);
        }

        //[HttpGet("{orderId}/shipper-confirmation-data")]
        //public async Task<ShipperConfirmationTemplateDataDto> GetShipperConfirmationData(int orderId)
        //{
        //    return await _shipperConfirmationDataBuilder.BuildAsync(orderId);
        //}
        [HttpGet("{orderId}/shipper-confirmation-data")]
        public async Task<List<ShipperConfirmationTemplateDataDto>> GetShipperConfirmationData(int orderId)
        {
            return await _shipperConfirmationDataBuilder.BuildAsync(orderId);
        }

        [HttpGet("{orderId}/truck-manifest-data")]
        public async Task<TruckManifestTemplateDataDto> GetTruckManifestData(int orderId)
        {
            return await _truckManifestDataBuilder.BuildAsync(orderId);
        }

        [HttpGet("{orderId}/buyer-confirmation-data")]
        public async Task<BuyerConfirmationTemplateDataDto> GetBuyerConfirmationData(int orderId)
        {
            return await _buyerConfirmationDataBuilder.BuildAsync(orderId);
        }

        [HttpGet("{orderId}/delivery-confirmation-data")]
        public async Task<DeliveryConfirmationTemplateDataDto> GetDeliveryConfirmationData(int orderId)
        {
            return await _deliveryConfirmationDataBuilder.BuildAsync(orderId);
        }

        [HttpGet("{orderId}/canadian-confirmation-data")]
        public async Task<CanadianConfirmationTemplateDataDto> GetCanadianConfirmationData(int orderId)
        {
            return await _canadianConfirmationDataBuilder.BuildAsync(orderId);
        }

        [HttpGet("{orderId}/file-jacket-data")]
        public async Task<FileJacketTemplateDataDto> GetFileJacketData(int orderId)
        {
            return await _fileJacketDataBuilder.BuildAsync(orderId);
        }
    }
}

//NOTE: BEING USED CURRENTLY -> Suspect to be removed
//[HttpPost]
//public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto orderDto)
//{
//    if (!ModelState.IsValid)
//        return BadRequest(ModelState);

//    try
//    {
//        // Create order and return the newly generated OrderId
//        var createdOrderId = await _orderService.CreateOrderAsync(orderDto);

//        // Fetch the created order to include CustomId in the notification
//        var createdOrder = await _orderService.GetOrderByIdAsync(createdOrderId);

//        // Notify clients with both OrderId and CustomId
//        await _hubContext.Clients.All.SendAsync("OrderCreated", new
//        {
//            OrderId = createdOrderId,
//            createdOrder.CustomId
//        });

//        //_orderStatusHistoryService.CreateOrderStatusHistoryAsync(new Core.Domain.DTOs.Entities.Orders.OrderStatusHistory.CreateOrderStatusHistoryDto
//        //{
//        //    OrderId = createdOrderId,
//        //    OrderStatusId = createdOrder.OrderStatusId,
//        //    UpdatedByUserId = createdOrder.AuthorId
//        //});

//        // Return only OrderId as before
//        return CreatedAtAction(nameof(GetOrderById), new { orderId = createdOrderId }, createdOrderId);
//    }
//    catch (Exception ex)
//    {
//        // Log exception (optional)
//        return BadRequest(new { ex.Message });
//    }
//}

//NOTE: FIX REVIEW FRONT END TOO
//[HttpPut("{orderId}/status")]
//public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromBody] int newStatusId, string updatedByUserId)
//{
//    if (!ModelState.IsValid)
//        return BadRequest(ModelState);

//    try
//    {
//        await _orderService.UpdateOrderStatusAsync(orderId, newStatusId, updatedByUserId);

//        await _hubContext.Clients.All.SendAsync("OrderStatusUpdated", orderId, updatedByUserId);

//        return NoContent();
//    }
//    catch (Exception ex)
//    {
//        return BadRequest(new { ex.Message });
//    }
//}

// GET: api/Orders
//[HttpGet]
//public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
//{
//    var orders = await _orderService.get();
//    return Ok(orders);
//}

// POST: api/Orders
//[HttpPost]
//public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto orderDto)
//{
//    if (!ModelState.IsValid)
//        return BadRequest(ModelState);

//    try
//    {
//        var createdOrderId = await _orderService.CreateOrderAsync(orderDto);
//        await _hubContext.Clients.All.SendAsync("OrderCreated", orderDto);
//        return CreatedAtAction(nameof(GetOrderById), new { createdOrderId }, orderDto);
//    }
//    catch (Exception ex)
//    {
//        // Log the exception (optional)
//        return BadRequest(new { ex.Message });
//    }
//}

//[HttpGet("by-parentOrderId/{parentOrderId}")]
//public async Task<IActionResult> GetOrdersByParentOrderId(int parentOrderId)
//{
//    var orders = await _orderService.GetOrdersByParentOrderIdAsync(parentOrderId);

//    if (orders == null || orders.Count == 0)
//        return Ok(new List<GetOrderDto>());

//    return Ok(orders);
//}

//[HttpGet("parent-orders")]
//public async Task<IActionResult> GetParentOrders()
//{
//    var parentOrders = await _orderService.GetParentOrdersAsync();

//    if (parentOrders == null || parentOrders.Count == 0)
//        return Ok(new List<GetOrderDto>());

//    return Ok(parentOrders);
//}
