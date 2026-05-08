using ProducingAPI.Core.Domain.DTOs.Entities.Locations;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Locations
{
    public interface ILocationRepository : IBaseRepository<Location>
    {
        Task<PaginatedResult<GetLocationDto>> GetLocationsPaginatedAsync(LocationQueryParameters parameters);
    }
}
