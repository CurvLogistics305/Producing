using ProducingAPI.Core.Domain.DTOs.Entities.Products.Package.Traceability;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.Traceability;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Packages
{
    public class TraceabilityService(ITraceabilityRepository traceabilityRepository) : ITraceabilityService
    {
        private readonly ITraceabilityRepository _traceabilityRepository = traceabilityRepository;

        public async Task<GetTraceabilityDto> GetTraceabilityByIdAsync(int traceabilityId)
        {
            var traceability = await _traceabilityRepository.GetByIdAsync(traceabilityId) ??
                throw new Exception("Traceability not found");

            return new GetTraceabilityDto
            {
                TraceabilityId = traceability.TraceabilityId,
                BaseIdName = traceability.BaseIdName,
                AltBaseIdName = traceability.AltBaseIdName,
                SecondaryIdName = traceability.SecondaryIdName,
                AltSecondaryIdName = traceability.AltSecondaryIdName,
                TertiaryIdName = traceability.TertiaryIdName,
                AltTertiaryIdName = traceability.AltTertiaryIdName
            };
        }

        public async Task<List<GetTraceabilityDto>> GetAllTraceabilitiesAsync()
        {
            var traceabilities = await _traceabilityRepository.GetAllAsync();

            return [.. traceabilities.Select(t => new GetTraceabilityDto
            {
                TraceabilityId = t.TraceabilityId,
                BaseIdName = t.BaseIdName,
                AltBaseIdName = t.AltBaseIdName,
                SecondaryIdName = t.SecondaryIdName,
                AltSecondaryIdName = t.AltSecondaryIdName,
                TertiaryIdName = t.TertiaryIdName,
                AltTertiaryIdName = t.AltTertiaryIdName
            })];
        }

        public async Task<int> CreateTraceabilityAsync(CreateTraceabilityDto traceabilityDto)
        {
            var traceability = new Traceability
            {
                BaseIdName = traceabilityDto.BaseIdName,
                AltBaseIdName = traceabilityDto.AltBaseIdName,
                SecondaryIdName = traceabilityDto.SecondaryIdName,
                AltSecondaryIdName = traceabilityDto.AltSecondaryIdName,
                TertiaryIdName = traceabilityDto.TertiaryIdName,
                AltTertiaryIdName = traceabilityDto.AltTertiaryIdName
            };

            await _traceabilityRepository.AddAsync(traceability);

            return traceability.TraceabilityId;
        }

        public async Task UpdateTraceabilityAsync(int traceabilityId, UpdateTraceabilityDto traceabilityDto)
        {
            var traceability = await _traceabilityRepository.GetByIdAsync(traceabilityId) ??
                throw new Exception("Traceability not found");

            traceability.BaseIdName = traceabilityDto.BaseIdName;
            traceability.AltBaseIdName = traceabilityDto.AltBaseIdName;
            traceability.SecondaryIdName = traceabilityDto.SecondaryIdName;
            traceability.AltSecondaryIdName = traceabilityDto.AltSecondaryIdName;
            traceability.TertiaryIdName = traceabilityDto.TertiaryIdName;
            traceability.AltTertiaryIdName = traceabilityDto.AltTertiaryIdName;

            await _traceabilityRepository.UpdateAsync(traceability);
        }

        public async Task DeleteTraceabilityAsync(int traceabilityId)
        {
            await _traceabilityRepository.DeleteAsync(traceabilityId);
        }
    }
}
