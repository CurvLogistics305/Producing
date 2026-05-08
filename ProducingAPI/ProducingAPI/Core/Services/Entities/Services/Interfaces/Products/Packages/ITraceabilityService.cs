using ProducingAPI.Core.Domain.DTOs.Entities.Products.Package.Traceability;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.Traceability;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages
{
    public interface ITraceabilityService
    {
        Task<int> CreateTraceabilityAsync(CreateTraceabilityDto traceabilityDto);
        Task DeleteTraceabilityAsync(int traceabilityId);
        Task<List<GetTraceabilityDto>> GetAllTraceabilitiesAsync();
        Task<GetTraceabilityDto> GetTraceabilityByIdAsync(int traceabilityId);
        Task UpdateTraceabilityAsync(int traceabilityId, UpdateTraceabilityDto traceabilityDto);
    }
}
