using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.ShipmentEndDate;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates
{
    public interface IShipmentEndDateService
    {
        Task<GetShipmentEndDateDto> GetShipmentEndDateByIdAsync(int shipmentEndDateId);
        Task<List<GetShipmentEndDateDto>> GetAllShipmentEndDatesAsync();
        Task CreateShipmentEndDateAsync(CreateShipmentEndDateDto shipmentEndDateDto);
        Task UpdateShipmentEndDateAsync(int shipmentEndDateId, UpdateShipmentEndDateDto shipmentEndDateDto);
        Task DeleteShipmentEndDateAsync(int shipmentEndDateId);
    }
}
