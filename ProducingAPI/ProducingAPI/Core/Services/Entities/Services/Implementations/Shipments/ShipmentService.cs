using ProducingAPI.Core.Domain.DTOs.Entities.Shipments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.LookUps.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class ShipmentService(
            IShipmentRepository shipmentRepository,
            IOrderLookupService orderLookupService,
            IShipmentStatusService shipmentStatusService,
            ITransportationService transportationService,
            ITrackingService trackingService,
            ILaneService laneService) : IShipmentService
    {
        private readonly IShipmentRepository _shipmentRepository = shipmentRepository;
        private readonly IOrderLookupService _orderLookupService = orderLookupService;
        private readonly IShipmentStatusService _shipmentStatusService = shipmentStatusService;
        private readonly ITransportationService _transportationService = transportationService;
        private readonly ITrackingService _trackingService = trackingService;
        private readonly ILaneService _laneService = laneService;

        public async Task<GetShipmentDto> GetShipmentByIdAsync(int shipmentId)
        {
            var shipment = await _shipmentRepository.GetByIdAsync(shipmentId);

            return shipment == null
                ? throw new Exception("Shipment not found")
                : new GetShipmentDto
                {
                    ShipmentId = shipment.ShipmentId,
                    CustomId = shipment.CustomId,
                    Type = shipment.Type,
                    OrderId = shipment.OrderId,
                    ShipmentStatusId = shipment.ShipmentStatusId,
                    ShipmentStartDateId = shipment.ShipmentStartDateId,
                    ShipmentEndDateId = shipment.ShipmentEndDateId,
                    LtlShipment = shipment.LtlShipment,
                    Phase = shipment.Phase,
                    MarginId = shipment.MarginId,
                    Details = shipment.Details,
                    Origin = shipment.Origin,
                    Destination = shipment.Destination,
                    TransportationId = shipment.TransportationId,
                    TrackingId = shipment.TrackingId,
                    LaneId = shipment.LaneId
                    //NOTE: Correct service injection
                    //,
                    //GlobalRouteIds = shipment.GlobalRoutes.Select(gr => gr.GlobalRouteId).ToList(),
                    //ModeInfoIds = shipment.ModeInfos.Select(mi => mi.ModeInfoId).ToList(),
                    //GroupIds = shipment.Groups.Select(g => g.GroupId).ToList(),
                    //EquipmentIds = shipment.Equipments.Select(e => e.EquipmentId).ToList(),
                    //ContributorIds = shipment.Contributors.Select(c => c.ContributorId).ToList()
                };
        }

        public async Task<List<GetShipmentDto>> GetAllShipmentsAsync()
        {
            var shipments = await _shipmentRepository.GetAllAsync();

            return [.. shipments.Select(s => new GetShipmentDto
            {
                ShipmentId = s.ShipmentId,
                CustomId = s.CustomId,
                Type = s.Type,
                OrderId = s.OrderId,
                ShipmentStatusId = s.ShipmentStatusId,
                ShipmentStartDateId = s.ShipmentStartDateId,
                ShipmentEndDateId = s.ShipmentEndDateId,
                LtlShipment = s.LtlShipment,
                Phase = s.Phase,
                MarginId = s.MarginId,
                Details = s.Details,
                Origin = s.Origin,
                Destination = s.Destination,
                TransportationId = s.TransportationId,
                TrackingId = s.TrackingId,
                LaneId = s.LaneId
                //NOTE: Correct service injection
                //,
                //GlobalRouteIds = s.GlobalRoutes.Select(gr => gr.GlobalRouteId).ToList(),
                //ModeInfoIds = s.ModeInfos.Select(mi => mi.ModeInfoId).ToList(),
                //GroupIds = s.Groups.Select(g => g.GroupId).ToList(),
                //EquipmentIds = s.Equipments.Select(e => e.EquipmentId).ToList(),
                //ContributorIds = s.Contributors.Select(c => c.ContributorId).ToList()
            })];
        }

        public async Task<int> CreateShipmentAsync(CreateShipmentDto shipmentDto)
        {
            var order = await _orderLookupService.GetOrderDtoByIdAsync(shipmentDto.OrderId);
            var shipmentStatus = await _shipmentStatusService.GetShipmentStatusByIdAsync(shipmentDto.ShipmentStatusId);
            var transportation = await _transportationService.GetTransportationByIdAsync(shipmentDto.TransportationId);
            var tracking = await _trackingService.GetTrackingByIdAsync(shipmentDto.TrackingId);
            var lane = await _laneService.GetLaneByIdAsync(shipmentDto.LaneId);

            if (order == null || shipmentStatus == null || transportation == null || tracking == null || lane == null)
                throw new Exception("Related entity not found");

            var shipment = new Shipment
            {
                CustomId = shipmentDto.CustomId,
                Type = shipmentDto.Type,
                OrderId = shipmentDto.OrderId,
                ShipmentStatusId = shipmentDto.ShipmentStatusId,
                ShipmentStartDateId = shipmentDto.ShipmentStartDateId,
                ShipmentEndDateId = shipmentDto.ShipmentEndDateId,
                LtlShipment = shipmentDto.LtlShipment,
                Phase = shipmentDto.Phase,
                MarginId = shipmentDto.MarginId,
                Details = shipmentDto.Details,
                Origin = shipmentDto.Origin,
                Destination = shipmentDto.Destination,
                TransportationId = shipmentDto.TransportationId,
                TrackingId = shipmentDto.TrackingId,
                LaneId = shipmentDto.LaneId
            };

            await _shipmentRepository.AddAsync(shipment);

            return shipment.ShipmentId;
        }

        public async Task UpdateShipmentAsync(int shipmentId, UpdateShipmentDto shipmentDto)
        {
            var shipment = await _shipmentRepository.GetByIdAsync(shipmentId) ??
                throw new Exception("Shipment not found");

            shipment.CustomId = shipmentDto.CustomId;
            shipment.Type = shipmentDto.Type;
            shipment.OrderId = shipmentDto.OrderId;
            shipment.ShipmentStatusId = shipmentDto.ShipmentStatusId;
            shipment.ShipmentStartDateId = shipmentDto.ShipmentStartDateId;
            shipment.ShipmentEndDateId = shipmentDto.ShipmentEndDateId;
            shipment.LtlShipment = shipmentDto.LtlShipment;
            shipment.Phase = shipmentDto.Phase;
            shipment.MarginId = shipmentDto.MarginId;
            shipment.Details = shipmentDto.Details;
            shipment.Origin = shipmentDto.Origin;
            shipment.Destination = shipmentDto.Destination;
            shipment.TransportationId = shipmentDto.TransportationId;
            shipment.TrackingId = shipmentDto.TrackingId;
            shipment.LaneId = shipmentDto.LaneId;

            await _shipmentRepository.UpdateAsync(shipment);
        }

        public async Task DeleteShipmentAsync(int shipmentId)
        {
            await _shipmentRepository.DeleteAsync(shipmentId);
        }
    }
}
