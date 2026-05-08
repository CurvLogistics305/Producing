using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes
{
    public class StopLevelFragmentDistance
    {
        [Key]
        public int StopLevelFragmentDistanceId { get; set; }
        public int Value { get; set; }
        public string Units { get; set; }
    }
}
