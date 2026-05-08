using ProducingAPI.Core.Domain.DTOs.Entities.Locations;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Extensions.Queryables;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Locations;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Locations
{
    public class LocationRepository(ApplicationDbContext context)
            : BaseRepository<Location>(context), ILocationRepository
    {
        public async Task<PaginatedResult<GetLocationDto>> GetLocationsPaginatedAsync(LocationQueryParameters parameters)
        {
            // 1) Base query
            var query = _context.Locations.AsQueryable();

            // 2) Full-text-ish SearchTerm
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.Trim().ToLower();
                query = query.Where(l =>
                    l.Name.ToLower().Contains(term) ||
                    (l.City ?? "").ToLower().Contains(term) ||
                    (l.State ?? "").ToLower().Contains(term) ||
                    (l.LoCode ?? "").ToLower().Contains(term) ||
                    (l.LocationType ?? "").ToLower().Contains(term) ||
                    (l.SpecialInstructions ?? "").ToLower().Contains(term) ||
                    (l.Directions ?? "").ToLower().Contains(term));
            }

            // 3) Specific filters
            if (!string.IsNullOrWhiteSpace(parameters.Name))
                query = query.Where(l => l.Name.Contains(parameters.Name));

            if (!string.IsNullOrWhiteSpace(parameters.City))
                query = query.Where(l => l.City.Contains(parameters.City));

            if (!string.IsNullOrWhiteSpace(parameters.State))
                query = query.Where(l => l.State.Contains(parameters.State));

            if (!string.IsNullOrWhiteSpace(parameters.LoCode))
                query = query.Where(l => l.LoCode.Contains(parameters.LoCode));

            if (parameters.CrossDock.HasValue)
                query = query.Where(l => l.CrossDock == parameters.CrossDock.Value);

            if (parameters.ColdStorage.HasValue)
                query = query.Where(l => l.ColdStorage == parameters.ColdStorage.Value);

            if (parameters.Warehouse.HasValue)
                query = query.Where(l => l.Warehouse == parameters.Warehouse.Value);

            if (parameters.CreatedDateFrom.HasValue)
                query = query.Where(l => l.CreatedDate >= parameters.CreatedDateFrom.Value);

            if (parameters.CreatedDateTo.HasValue)
            {
                var toDate = parameters.CreatedDateTo.Value.Date.AddDays(1);
                query = query.Where(l => l.CreatedDate < toDate);
            }

            // 4) Allowed sort fields
            var sortMap = new Dictionary<string, Expression<Func<Location, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Name"] = l => l.Name,
                ["City"] = l => l.City,
                ["State"] = l => l.State,
                ["LoCode"] = l => l.LoCode,
                ["CreatedDate"] = l => l.CreatedDate
            };

            // 5) Projection
            Expression<Func<Location, GetLocationDto>> projection = l => new GetLocationDto
            {
                // BaseEntityDto fields
                CreatedById = l.CreatedById,
                UpdatedById = l.UpdatedById,
                CreatedDate = l.CreatedDate,
                LastUpdatedOn = l.LastUpdatedOn,

                // Location fields
                LocationId = l.LocationId,
                ContactInfoId = l.ContactInfoId,
                Name = l.Name,
                LocationType = l.LocationType,
                HoursOfOperation = l.HoursOfOperation,
                ShippingHours = l.ShippingHours,
                ReceivingHours = l.ReceivingHours,
                CrossDock = l.CrossDock,
                ColdStorage = l.ColdStorage,
                Warehouse = l.Warehouse,
                UseApptAsDwellTime = l.UseApptAsDwellTime,
                LoCode = l.LoCode,
                SpecialInstructions = l.SpecialInstructions,
                Directions = l.Directions,
                SchedulingInfo = l.SchedulingInfo,
                LtlShipmentService = l.LtlShipmentService,
                City = l.City,
                State = l.State,
                Lon = l.Lon,
                Lat = l.Lat,
                NextEta = l.NextEta,
                NextEtaCalVal = l.NextEtaCalVal,
                NextArrivalTime = l.NextArrivalTime,
                NextMiles = l.NextMiles
            };

            // 6) Delegate to helper
            return await query.PaginateAsync(
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize,
                sortBy: parameters.SortBy,
                sortDirection: parameters.SortDirection,
                sortSelectors: sortMap,
                projection: projection
            );
        }
    }
}
