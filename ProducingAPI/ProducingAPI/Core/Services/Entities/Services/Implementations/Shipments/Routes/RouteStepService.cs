using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RouteStep;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Routes
{
    public class RouteStepService(IRouteStepRepository routeStepRepository) : IRouteStepService
    {
        private readonly IRouteStepRepository _routeStepRepository = routeStepRepository;

        public async Task<GetRouteStepDto> GetRouteStepByIdAsync(int routeStepId)
        {
            var routeStep = await _routeStepRepository.GetByIdAsync(routeStepId);

            return routeStep == null
                ? throw new Exception("RouteStep not found")
                : new GetRouteStepDto
                {
                    RouteStepId = routeStep.RouteStepId,
                    CountGeoWayPoints = routeStep.CountGeoWayPoints,
                    VisitedGeoWayPoints = routeStep.VisitedGeoWayPoints,
                    StepsPolyline = routeStep.StepsPolyline
                };
        }

        public async Task<List<GetRouteStepDto>> GetAllRouteStepsAsync()
        {
            var routeSteps = await _routeStepRepository.GetAllAsync();

            return routeSteps.Select(rs => new GetRouteStepDto
            {
                RouteStepId = rs.RouteStepId,
                CountGeoWayPoints = rs.CountGeoWayPoints,
                VisitedGeoWayPoints = rs.VisitedGeoWayPoints,
                StepsPolyline = rs.StepsPolyline
            }).ToList();
        }

        public async Task<int> CreateRouteStepAsync(CreateRouteStepDto routeStepDto)
        {
            var routeStep = new RouteStep
            {
                CountGeoWayPoints = routeStepDto.CountGeoWayPoints,
                VisitedGeoWayPoints = routeStepDto.VisitedGeoWayPoints,
                StepsPolyline = routeStepDto.StepsPolyline
            };

            await _routeStepRepository.AddAsync(routeStep);

            return routeStep.RouteStepId;
        }

        public async Task UpdateRouteStepAsync(int routeStepId, UpdateRouteStepDto routeStepDto)
        {
            var routeStep = await _routeStepRepository.GetByIdAsync(routeStepId) ??
                throw new Exception("RouteStep not found");

            routeStep.CountGeoWayPoints = routeStepDto.CountGeoWayPoints;
            routeStep.VisitedGeoWayPoints = routeStepDto.VisitedGeoWayPoints;
            routeStep.StepsPolyline = routeStepDto.StepsPolyline;

            await _routeStepRepository.UpdateAsync(routeStep);
        }

        public async Task DeleteRouteStepAsync(int routeStepId)
        {
            await _routeStepRepository.DeleteAsync(routeStepId);
        }
    }
}
