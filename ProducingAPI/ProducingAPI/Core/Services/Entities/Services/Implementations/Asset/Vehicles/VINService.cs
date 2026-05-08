using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.VIN;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Vehicle;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Vehicles;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset.Vehicles;

namespace ProducingAPI.Core.Services.Entities.Implementations.Asset.Vehicles
{
    public class VINService(IVINRepository vinRepository) : IVINService
    {
        private readonly IVINRepository _vinRepository = vinRepository;

        public async Task<List<GetVinDto>> GetAllVinsAsync()
        {
            var vins = await _vinRepository.GetAllAsync();

            return vins.Select(v => new GetVinDto
            {
                VINId = v.VINId,
                VinNumber = v.VinNumber,
                Make = v.Make,
                Model = v.Model,
                Year = v.Year,
                MonetaryValueId = v.MonetaryValueId,
                MeasurementIds = v.Measurements.Select(m => m.MeasurementId).ToList()
            }).ToList();
        }

        public async Task<GetVinDto> GetVinByIdAsync(int vinId)
        {
            var vin = await _vinRepository.GetByIdAsync(vinId) ??
                      throw new Exception("VIN not found");

            return new GetVinDto
            {
                VINId = vin.VINId,
                VinNumber = vin.VinNumber,
                Make = vin.Make,
                Model = vin.Model,
                Year = vin.Year,
                MonetaryValueId = vin.MonetaryValueId,
                MeasurementIds = vin.Measurements.Select(m => m.MeasurementId).ToList()
            };
        }

        public async Task<int> CreateVinAsync(CreateVinDto vinDto)
        {
            var vin = new VIN
            {
                VinNumber = vinDto.VinNumber,
                Make = vinDto.Make,
                Model = vinDto.Model,
                Year = vinDto.Year,
                MonetaryValueId = vinDto.MonetaryValueId
            };

            await _vinRepository.AddAsync(vin);
            return vin.VINId;
        }

        public async Task UpdateVinAsync(int vinId, UpdateVinDto vinDto)
        {
            var vin = await _vinRepository.GetByIdAsync(vinId) ??
                      throw new Exception("VIN not found");

            vin.VinNumber = vinDto.VinNumber;
            vin.Make = vinDto.Make;
            vin.Model = vinDto.Model;
            vin.Year = vinDto.Year;
            vin.MonetaryValueId = vinDto.MonetaryValueId;

            await _vinRepository.UpdateAsync(vin);
        }

        public async Task DeleteVinAsync(int vinId)
        {
            await _vinRepository.DeleteAsync(vinId);
        }
    }
}
