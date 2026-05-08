namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps.PickUpLocation
{
    public class UpdatePickUpLocationDto
    {
        public int GlobalShipLocationId { get; set; }

        public string Name { get; set; }

        public int LocationId { get; set; }
    }
}
