using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes;
using Route = ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes.Route;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Routes
{
    public class RouteService(IRouteRepository routeRepository) : IRouteService
    {
        private readonly IRouteRepository _routeRepository = routeRepository;

        public async Task<GetRouteDto> GetRouteByIdAsync(int routeId)
        {
            var route = await _routeRepository.GetByIdAsync(routeId);
            return route == null
                ? throw new Exception("Route not found")
                : new GetRouteDto
                {
                    RouteId = route.RouteId,
                    GlobalLocationId = route.GlobalLocationId,
                    StopType = route.StopType,
                    AddressId = route.AddressId,
                    Sequence = route.Sequence,
                    State = route.State,
                    AppointmentNo = route.AppointmentNo,
                    AppointmentId = route.AppointmentId,
                    OriginalAppointmentId = route.OriginalAppointmentId,
                    ShipmentAttributeId = route.ShipmentAttributeId
                };
        }

        public async Task<List<GetRouteDto>> GetAllRoutesAsync()
        {
            var routes = await _routeRepository.GetAllAsync();

            return routes.Select(r => new GetRouteDto
            {
                RouteId = r.RouteId,
                GlobalLocationId = r.GlobalLocationId,
                StopType = r.StopType,
                AddressId = r.AddressId,
                Sequence = r.Sequence,
                State = r.State,
                AppointmentNo = r.AppointmentNo,
                AppointmentId = r.AppointmentId,
                OriginalAppointmentId = r.OriginalAppointmentId,
                ShipmentAttributeId = r.ShipmentAttributeId
            }).ToList();
        }

        public async Task<int> CreateRouteAsync(CreateRouteDto routeDto)
        {
            var route = new Route
            {
                GlobalLocationId = routeDto.GlobalLocationId,
                StopType = routeDto.StopType,
                AddressId = routeDto.AddressId,
                Sequence = routeDto.Sequence,
                State = routeDto.State,
                AppointmentNo = routeDto.AppointmentNo,
                AppointmentId = routeDto.AppointmentId,
                OriginalAppointmentId = routeDto.OriginalAppointmentId,
                ShipmentAttributeId = routeDto.ShipmentAttributeId
            };

            await _routeRepository.AddAsync(route);

            return route.RouteId;
        }

        public async Task UpdateRouteAsync(int routeId, UpdateRouteDto routeDto)
        {
            var route = await _routeRepository.GetByIdAsync(routeId) ??
                throw new Exception("Route not found");

            route.GlobalLocationId = routeDto.GlobalLocationId;
            route.StopType = routeDto.StopType;
            route.AddressId = routeDto.AddressId;
            route.Sequence = routeDto.Sequence;
            route.State = routeDto.State;
            route.AppointmentNo = routeDto.AppointmentNo;
            route.AppointmentId = routeDto.AppointmentId;
            route.OriginalAppointmentId = routeDto.OriginalAppointmentId;
            route.ShipmentAttributeId = routeDto.ShipmentAttributeId;

            await _routeRepository.UpdateAsync(route);
        }

        public async Task DeleteRouteAsync(int routeId)
        {
            await _routeRepository.DeleteAsync(routeId);
        }
    }
}
