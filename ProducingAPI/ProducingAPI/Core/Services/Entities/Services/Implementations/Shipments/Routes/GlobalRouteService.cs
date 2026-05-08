using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.GlobalRoute;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Routes
{
    public class GlobalRouteService(IGlobalRouteRepository globalRouteRepository) : IGlobalRouteService
    {
        private readonly IGlobalRouteRepository _globalRouteRepository = globalRouteRepository;

        public async Task<GetGlobalRouteDto> GetGlobalRouteByIdAsync(int globalRouteId)
        {
            var globalRoute = await _globalRouteRepository.GetByIdAsync(globalRouteId);
            return globalRoute == null
                ? throw new Exception("GlobalRoute not found")
                : new GetGlobalRouteDto
                {
                    GlobalRouteId = globalRoute.GlobalRouteId,
                    GlobalLocationId = globalRoute.GlobalLocationId,
                    AppointmentNo = globalRoute.AppointmentNo,
                    Name = globalRoute.Name,
                    SchedulingType = globalRoute.SchedulingType,
                    StopType = globalRoute.StopType,
                    TimeZone = globalRoute.TimeZone,
                    Locode = globalRoute.Locode,
                    SegmentId = globalRoute.SegmentId,
                    SegmentSequence = globalRoute.SegmentSequence,
                    Sequence = globalRoute.Sequence,
                    State = globalRoute.State,
                    AppointmentId = globalRoute.AppointmentId,
                    ShipmentAttributeId = globalRoute.ShipmentAttributeId,
                    ExpectedDwellTimeId = globalRoute.ExpectedDwellTimeId,
                    LayoverTimeId = globalRoute.LayoverTimeId,
                    PlannedDateId = globalRoute.PlannedDateId,
                    OriginalAppointmentDateId = globalRoute.OriginalAppointmentDateId,
                    PlannedAppointmentDateId = globalRoute.PlannedAppointmentDateId,
                    TransportationId = globalRoute.TransportationId,
                    FragmentDistanceId = globalRoute.FragmentDistanceId,
                    StopLevelFragmentDistanceId = globalRoute.StopLevelFragmentDistanceId,
                    //NOTE: URGJENT kqyre
                    //CustomerOrders = [..globalRoute.Orders.Select(o => o.Order)], //change this line to use where order type is Customer (assume OrderTypeId 2 is customer)
                    //CarrierOrders = [.. globalRoute.Orders.Select(o => o.OrderId)] //change this line to use where order type is Carrier (assume OrderTypeId 3 is carrier)
                };
        }

        public async Task<List<GetGlobalRouteDto>> GetAllGlobalRoutesAsync()
        {
            var globalRoutes = await _globalRouteRepository.GetAllAsync();

            return [.. globalRoutes.Select(gr => new GetGlobalRouteDto
            {
                GlobalRouteId = gr.GlobalRouteId,
                GlobalLocationId = gr.GlobalLocationId,
                AppointmentNo = gr.AppointmentNo,
                Name = gr.Name,
                SchedulingType = gr.SchedulingType,
                StopType = gr.StopType,
                TimeZone = gr.TimeZone,
                Locode = gr.Locode,
                SegmentId = gr.SegmentId,
                SegmentSequence = gr.SegmentSequence,
                Sequence = gr.Sequence,
                State = gr.State,
                AppointmentId = gr.AppointmentId,
                ShipmentAttributeId = gr.ShipmentAttributeId,
                ExpectedDwellTimeId = gr.ExpectedDwellTimeId,
                LayoverTimeId = gr.LayoverTimeId,
                PlannedDateId = gr.PlannedDateId,
                OriginalAppointmentDateId = gr.OriginalAppointmentDateId,
                PlannedAppointmentDateId = gr.PlannedAppointmentDateId,
                TransportationId = gr.TransportationId,
                FragmentDistanceId = gr.FragmentDistanceId,
                StopLevelFragmentDistanceId = gr.StopLevelFragmentDistanceId,
                CustomerOrders = [.. gr.CustomerOrder.Select(o => o.OrderId)],
                CarrierOrders = [.. gr.CarrierOrder.Select(o => o.OrderId)]
            })];
        }

        public async Task<int> CreateGlobalRouteAsync(CreateGlobalRouteDto globalRouteDto)
        {
            var globalRoute = new GlobalRoute
            {
                GlobalLocationId = globalRouteDto.GlobalLocationId,
                AppointmentNo = globalRouteDto.AppointmentNo,
                Name = globalRouteDto.Name,
                SchedulingType = globalRouteDto.SchedulingType,
                StopType = globalRouteDto.StopType,
                TimeZone = globalRouteDto.TimeZone,
                Locode = globalRouteDto.Locode,
                SegmentId = globalRouteDto.SegmentId,
                SegmentSequence = globalRouteDto.SegmentSequence,
                Sequence = globalRouteDto.Sequence,
                State = globalRouteDto.State,
                AppointmentId = globalRouteDto.AppointmentId,
                ShipmentAttributeId = globalRouteDto.ShipmentAttributeId,
                ExpectedDwellTimeId = globalRouteDto.ExpectedDwellTimeId,
                LayoverTimeId = globalRouteDto.LayoverTimeId,
                PlannedDateId = globalRouteDto.PlannedDateId,
                OriginalAppointmentDateId = globalRouteDto.OriginalAppointmentDateId,
                PlannedAppointmentDateId = globalRouteDto.PlannedAppointmentDateId,
                TransportationId = globalRouteDto.TransportationId,
                FragmentDistanceId = globalRouteDto.FragmentDistanceId,
                StopLevelFragmentDistanceId = globalRouteDto.StopLevelFragmentDistanceId,
                // NOTE: Ka mundsi qe so mire, related entities mi kqyr
            };

            await _globalRouteRepository.AddAsync(globalRoute);

            return globalRoute.GlobalRouteId;
        }

        public async Task UpdateGlobalRouteAsync(int globalRouteId, UpdateGlobalRouteDto globalRouteDto)
        {
            var globalRoute = await _globalRouteRepository.GetByIdAsync(globalRouteId) ??
                throw new Exception("GlobalRoute not found");

            globalRoute.GlobalLocationId = globalRouteDto.GlobalLocationId;
            globalRoute.AppointmentNo = globalRouteDto.AppointmentNo;
            globalRoute.Name = globalRouteDto.Name;
            globalRoute.SchedulingType = globalRouteDto.SchedulingType;
            globalRoute.StopType = globalRouteDto.StopType;
            globalRoute.TimeZone = globalRouteDto.TimeZone;
            globalRoute.Locode = globalRouteDto.Locode;
            globalRoute.SegmentId = globalRouteDto.SegmentId;
            globalRoute.SegmentSequence = globalRouteDto.SegmentSequence;
            globalRoute.Sequence = globalRouteDto.Sequence;
            globalRoute.State = globalRouteDto.State;
            globalRoute.AppointmentId = globalRouteDto.AppointmentId;
            globalRoute.ShipmentAttributeId = globalRouteDto.ShipmentAttributeId;
            globalRoute.ExpectedDwellTimeId = globalRouteDto.ExpectedDwellTimeId;
            globalRoute.LayoverTimeId = globalRouteDto.LayoverTimeId;
            globalRoute.PlannedDateId = globalRouteDto.PlannedDateId;
            globalRoute.OriginalAppointmentDateId = globalRouteDto.OriginalAppointmentDateId;
            globalRoute.PlannedAppointmentDateId = globalRouteDto.PlannedAppointmentDateId;
            globalRoute.TransportationId = globalRouteDto.TransportationId;
            globalRoute.FragmentDistanceId = globalRouteDto.FragmentDistanceId;
            globalRoute.StopLevelFragmentDistanceId = globalRouteDto.StopLevelFragmentDistanceId;

            await _globalRouteRepository.UpdateAsync(globalRoute);
        }

        public async Task DeleteGlobalRouteAsync(int globalRouteId)
        {
            await _globalRouteRepository.DeleteAsync(globalRouteId);
        }
    }
}
