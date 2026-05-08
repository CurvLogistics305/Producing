using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.Measurement;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Asset.Vehicles
{
    public interface IMeasurementService
    {
        Task<int> CreateMeasurementAsync(CreateMeasurementDto measurementDto);
        Task DeleteMeasurementAsync(int measurementId);
        Task<List<GetMeasurementDto>> GetAllMeasurementsAsync();
        Task<GetMeasurementDto> GetMeasurementByIdAsync(int measurementId);
        Task UpdateMeasurementAsync(int measurementId, UpdateMeasurementDto measurementDto);
    }
}
