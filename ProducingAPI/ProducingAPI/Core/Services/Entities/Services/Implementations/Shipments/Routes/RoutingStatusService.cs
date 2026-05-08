using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RoutingStatus;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Routes
{
    public class RoutingStatusService(IRoutingStatusRepository routingStatusRepository) : IRoutingStatusService
    {
        private readonly IRoutingStatusRepository _routingStatusRepository = routingStatusRepository;

        public async Task<GetRoutingStatusDto> GetRoutingStatusByIdAsync(int routingStatusId)
        {
            var routingStatus = await _routingStatusRepository.GetByIdAsync(routingStatusId);

            return routingStatus == null
                ? throw new Exception("RoutingStatus not found")
                : new GetRoutingStatusDto
                {
                    RoutingStatusId = routingStatus.RoutingStatusId,
                    Key = routingStatus.Key,
                    Value = routingStatus.Value
                };
        }

        public async Task<List<GetRoutingStatusDto>> GetAllRoutingStatusesAsync()
        {
            var routingStatuses = await _routingStatusRepository.GetAllAsync();

            return routingStatuses.Select(rs => new GetRoutingStatusDto
            {
                RoutingStatusId = rs.RoutingStatusId,
                Key = rs.Key,
                Value = rs.Value
            }).ToList();
        }

        public async Task<int> CreateRoutingStatusAsync(CreateRoutingStatusDto routingStatusDto)
        {
            var routingStatus = new RoutingStatus
            {
                Key = routingStatusDto.Key,
                Value = routingStatusDto.Value
            };

            await _routingStatusRepository.AddAsync(routingStatus);

            return routingStatus.RoutingStatusId;
        }

        public async Task UpdateRoutingStatusAsync(int routingStatusId, UpdateRoutingStatusDto routingStatusDto)
        {
            var routingStatus = await _routingStatusRepository.GetByIdAsync(routingStatusId) ??
                throw new Exception("RoutingStatus not found");

            routingStatus.Key = routingStatusDto.Key;
            routingStatus.Value = routingStatusDto.Value;

            await _routingStatusRepository.UpdateAsync(routingStatus);
        }

        public async Task DeleteRoutingStatusAsync(int routingStatusId)
        {
            await _routingStatusRepository.DeleteAsync(routingStatusId);
        }
    }
}
