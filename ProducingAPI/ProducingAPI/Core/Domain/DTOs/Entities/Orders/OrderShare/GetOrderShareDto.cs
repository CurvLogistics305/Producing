using ProducingAPI.Core.Domain.DTOs.Entities.User;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderShare
{
    public class GetOrderShareDto
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public string UserId { get; set; }
        public GetUserDto? User { get; set; }
    }
}
