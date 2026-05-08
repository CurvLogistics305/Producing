namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.LastEtaDetail
{
    public class GetLastEtaDetailDto
    {
        public int LastEtaDetailId { get; set; }
        public int GpsId { get; set; }  // Injected Gps DTO
    }
}
