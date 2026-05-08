using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatus;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatusHistory
{
    public class GetOrderStatusHistoryDto : BaseEntityDto
    {
        public int OrderStatusHistoryId { get; set; }
        public int OrderId { get; set; }
        public int OrderStatusId { get; set; }
        public GetOrderStatusDto OrderStatus { get; set; }

        public string? Comment { get; set; }
    }
}
