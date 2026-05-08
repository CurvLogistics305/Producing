using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RoutingSequence;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes;
using CarrierEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers.Carrier;


namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Routes
{
    public class RoutingSequenceService : IRoutingSequenceService
    {
        private readonly IRoutingSequenceRepository _routingSequenceRepository;

        public RoutingSequenceService(IRoutingSequenceRepository routingSequenceRepository)
        {
            _routingSequenceRepository = routingSequenceRepository;
        }

        public async Task<GetRoutingSequenceDto> GetRoutingSequenceByIdAsync(int routingSequenceId)
        {
            var routingSequence = await _routingSequenceRepository.GetByIdAsync(routingSequenceId);

            return routingSequence == null
                ? throw new Exception("RoutingSequence not found")
                : new GetRoutingSequenceDto
                {
                    RoutingSequenceId = routingSequence.RoutingSequenceId,
                    RoutingSequenceType = routingSequence.RoutingSequenceType,
                    Sequence = routingSequence.Sequence,
                    Rate = routingSequence.Rate,
                    Duration = routingSequence.Duration,
                    CarrierIds = routingSequence.Carriers.Select(c => c.CarrierId).ToList(),
                    EmailIds = routingSequence.Emails.Select(e => e.EmailId).ToList()
                };
        }

        public async Task<List<GetRoutingSequenceDto>> GetAllRoutingSequencesAsync()
        {
            var routingSequences = await _routingSequenceRepository.GetAllAsync();

            return routingSequences.Select(rs => new GetRoutingSequenceDto
            {
                RoutingSequenceId = rs.RoutingSequenceId,
                RoutingSequenceType = rs.RoutingSequenceType,
                Sequence = rs.Sequence,
                Rate = rs.Rate,
                Duration = rs.Duration,
                CarrierIds = rs.Carriers.Select(c => c.CarrierId).ToList(),
                EmailIds = rs.Emails.Select(e => e.EmailId).ToList()
            }).ToList();
        }

        public async Task<int> CreateRoutingSequenceAsync(CreateRoutingSequenceDto routingSequenceDto)
        {
            var routingSequence = new RoutingSequence
            {
                RoutingSequenceType = routingSequenceDto.RoutingSequenceType,
                Sequence = routingSequenceDto.Sequence,
                Rate = routingSequenceDto.Rate,
                Duration = routingSequenceDto.Duration,
                Carriers = routingSequenceDto.CarrierIds.Select(id => new CarrierEntity { CarrierId = id }).ToList(),
                Emails = routingSequenceDto.EmailIds.Select(id => new Email { EmailId = id }).ToList()
            };

            await _routingSequenceRepository.AddAsync(routingSequence);
            return routingSequence.RoutingSequenceId;
        }

        public async Task UpdateRoutingSequenceAsync(int routingSequenceId, UpdateRoutingSequenceDto routingSequenceDto)
        {
            var routingSequence = await _routingSequenceRepository.GetByIdAsync(routingSequenceId) ??
                throw new Exception("RoutingSequence not found");

            routingSequence.RoutingSequenceType = routingSequenceDto.RoutingSequenceType;
            routingSequence.Sequence = routingSequenceDto.Sequence;
            routingSequence.Rate = routingSequenceDto.Rate;
            routingSequence.Duration = routingSequenceDto.Duration;

            // Update Carriers and Emails associations
            routingSequence.Carriers = routingSequenceDto.CarrierIds.Select(id => new CarrierEntity { CarrierId = id }).ToList();
            routingSequence.Emails = routingSequenceDto.EmailIds.Select(id => new Email { EmailId = id }).ToList();

            await _routingSequenceRepository.UpdateAsync(routingSequence);
        }

        public async Task DeleteRoutingSequenceAsync(int routingSequenceId)
        {
            await _routingSequenceRepository.DeleteAsync(routingSequenceId);
        }
    }
}
