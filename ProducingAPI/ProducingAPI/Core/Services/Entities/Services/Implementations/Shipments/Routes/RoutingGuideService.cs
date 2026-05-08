using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RoutingGuide;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Routes
{
    public class RoutingGuideService(
        IRoutingGuideRepository routingGuideRepository
            //,
            //IUserGroupService userGroupService,
            //IRoutingSequenceService routingSequenceService
            ) : IRoutingGuideService
    {
        private readonly IRoutingGuideRepository _routingGuideRepository = routingGuideRepository;

        public async Task<GetRoutingGuideDto> GetRoutingGuideByIdAsync(int routingGuideId)
        {
            var routingGuide = await _routingGuideRepository.GetByIdAsync(routingGuideId);

            return routingGuide == null
                ? throw new Exception("RoutingGuide not found")
                : new GetRoutingGuideDto
                {
                    RoutingGuideId = routingGuide.RoutingGuideId,
                    CustomId = routingGuide.CustomId,
                    AuthorId = routingGuide.AuthorId,
                    AuthorName = $"{routingGuide.CreatedBy.FirstName} {routingGuide.CreatedBy.LastName}",
                    CustomerId = routingGuide.CustomerId,
                    CustomerName = routingGuide.Customer.Name,
                    OriginId = routingGuide.OriginId,
                    DestinationId = routingGuide.DestinationId,
                    StartDate = routingGuide.StartDate,
                    EndDate = routingGuide.EndDate,
                    ContractCount = routingGuide.ContractCount,
                    Name = routingGuide.Name,
                    EquipmentId = routingGuide.EquipmentId,
                    EquipmentType = routingGuide.Equipment.EquipmentType,
                    Mode = routingGuide.Mode,
                    ServiceType = routingGuide.ServiceType,
                    Size = routingGuide.Size,
                    IsHazmat = routingGuide.IsHazmat,
                    RoutingStatusId = routingGuide.RoutingStatusId,
                    RoutingStatus = routingGuide.RoutingStatus.Value,
                    RateRangeId = routingGuide.RateRangeId,
                    LowCostPrecedence = routingGuide.LowCostPrecedence,
                    RoutingSequenceIds = routingGuide.RoutingSequences.Select(rs => rs.RoutingSequenceId).ToList()
                };
        }

        public async Task<List<GetRoutingGuideDto>> GetAllRoutingGuidesAsync()
        {
            var routingGuides = await _routingGuideRepository.GetAllAsync();

            return routingGuides.Select(rg => new GetRoutingGuideDto
            {
                RoutingGuideId = rg.RoutingGuideId,
                CustomId = rg.CustomId,
                AuthorId = rg.AuthorId,
                AuthorName = $"{rg.CreatedBy.FirstName} {rg.CreatedBy.LastName}",
                CustomerId = rg.CustomerId,
                CustomerName = rg.Customer.Name,
                OriginId = rg.OriginId,
                DestinationId = rg.DestinationId,
                StartDate = rg.StartDate,
                EndDate = rg.EndDate,
                ContractCount = rg.ContractCount,
                Name = rg.Name,
                EquipmentId = rg.EquipmentId,
                EquipmentType = rg.Equipment.EquipmentType,
                Mode = rg.Mode,
                ServiceType = rg.ServiceType,
                Size = rg.Size,
                IsHazmat = rg.IsHazmat,
                RoutingStatusId = rg.RoutingStatusId,
                RoutingStatus = rg.RoutingStatus.Value,
                RateRangeId = rg.RateRangeId,
                LowCostPrecedence = rg.LowCostPrecedence,
                RoutingSequenceIds = rg.RoutingSequences.Select(rs => rs.RoutingSequenceId).ToList()
            }).ToList();
        }

        public async Task<int> CreateRoutingGuideAsync(CreateRoutingGuideDto routingGuideDto)
        {
            var routingGuide = new RoutingGuide
            {
                CustomId = routingGuideDto.CustomId,
                AuthorId = routingGuideDto.AuthorId,
                CustomerId = routingGuideDto.CustomerId,
                OriginId = routingGuideDto.OriginId,
                DestinationId = routingGuideDto.DestinationId,
                StartDate = routingGuideDto.StartDate,
                EndDate = routingGuideDto.EndDate,
                ContractCount = routingGuideDto.ContractCount,
                Name = routingGuideDto.Name,
                EquipmentId = routingGuideDto.EquipmentId,
                Mode = routingGuideDto.Mode,
                ServiceType = routingGuideDto.ServiceType,
                Size = routingGuideDto.Size,
                IsHazmat = routingGuideDto.IsHazmat,
                RoutingStatusId = routingGuideDto.RoutingStatusId,
                RateRangeId = routingGuideDto.RateRangeId,
                LowCostPrecedence = routingGuideDto.LowCostPrecedence
            };

            await _routingGuideRepository.AddAsync(routingGuide);

            return routingGuide.RoutingGuideId;
        }

        public async Task UpdateRoutingGuideAsync(int routingGuideId, UpdateRoutingGuideDto routingGuideDto)
        {
            var routingGuide = await _routingGuideRepository.GetByIdAsync(routingGuideId) ??
                throw new Exception("RoutingGuide not found");

            routingGuide.CustomId = routingGuideDto.CustomId;
            routingGuide.AuthorId = routingGuideDto.AuthorId;
            routingGuide.CustomerId = routingGuideDto.CustomerId;
            routingGuide.OriginId = routingGuideDto.OriginId;
            routingGuide.DestinationId = routingGuideDto.DestinationId;
            routingGuide.StartDate = routingGuideDto.StartDate;
            routingGuide.EndDate = routingGuideDto.EndDate;
            routingGuide.ContractCount = routingGuideDto.ContractCount;
            routingGuide.Name = routingGuideDto.Name;
            routingGuide.EquipmentId = routingGuideDto.EquipmentId;
            routingGuide.Mode = routingGuideDto.Mode;
            routingGuide.ServiceType = routingGuideDto.ServiceType;
            routingGuide.Size = routingGuideDto.Size;
            routingGuide.IsHazmat = routingGuideDto.IsHazmat;
            routingGuide.RoutingStatusId = routingGuideDto.RoutingStatusId;
            routingGuide.RateRangeId = routingGuideDto.RateRangeId;
            routingGuide.LowCostPrecedence = routingGuideDto.LowCostPrecedence;

            await _routingGuideRepository.UpdateAsync(routingGuide);
        }

        public async Task DeleteRoutingGuideAsync(int routingGuideId)
        {
            await _routingGuideRepository.DeleteAsync(routingGuideId);
        }
    }
}
