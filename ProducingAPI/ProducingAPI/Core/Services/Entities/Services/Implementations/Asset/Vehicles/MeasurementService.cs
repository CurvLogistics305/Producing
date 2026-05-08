using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.Measurement;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Vehicle;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Vehicles;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset.Vehicles;

namespace ProducingAPI.Core.Services.Entities.Implementations.Asset.Vehicles
{
    public class MeasurementService(IMeasurementRepository measurementRepository) : IMeasurementService
    {
        private readonly IMeasurementRepository _measurementRepository = measurementRepository;

        public async Task<List<GetMeasurementDto>> GetAllMeasurementsAsync()
        {
            var measurements = await _measurementRepository.GetAllAsync();
            return measurements.Select(m => new GetMeasurementDto
            {
                MeasurementId = m.MeasurementId,
                Type = m.Type,
                VINId = m.VINId,
                Value = m.Value,
                Unit = m.Unit
            }).ToList();
        }

        public async Task<GetMeasurementDto> GetMeasurementByIdAsync(int measurementId)
        {
            var measurement = await _measurementRepository.GetByIdAsync(measurementId) ??
                              throw new Exception("Measurement not found");

            return new GetMeasurementDto
            {
                MeasurementId = measurement.MeasurementId,
                Type = measurement.Type,
                VINId = measurement.VINId,
                Value = measurement.Value,
                Unit = measurement.Unit
            };
        }

        public async Task<int> CreateMeasurementAsync(CreateMeasurementDto measurementDto)
        {
            var measurement = new Measurement
            {
                Type = measurementDto.Type,
                VINId = measurementDto.VINId,
                Value = measurementDto.Value,
                Unit = measurementDto.Unit
            };

            await _measurementRepository.AddAsync(measurement);
            return measurement.MeasurementId;
        }

        public async Task UpdateMeasurementAsync(int measurementId, UpdateMeasurementDto measurementDto)
        {
            var measurement = await _measurementRepository.GetByIdAsync(measurementId) ??
                              throw new Exception("Measurement not found");

            measurement.Type = measurementDto.Type;
            measurement.VINId = measurementDto.VINId;
            measurement.Value = measurementDto.Value;
            measurement.Unit = measurementDto.Unit;

            await _measurementRepository.UpdateAsync(measurement);
        }

        public async Task DeleteMeasurementAsync(int measurementId)
        {
            await _measurementRepository.DeleteAsync(measurementId);
        }
    }
}
