namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderShipment
{
    public class CreateOrderShipmentDto
    {
        public int OrderId { get; set; }
        public int ShipmentId { get; set; }
    }
}
