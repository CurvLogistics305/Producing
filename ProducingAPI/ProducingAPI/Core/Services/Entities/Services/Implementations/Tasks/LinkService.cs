using ProducingAPI.Core.Domain.DTOs.Entities.Tasks.Link;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Tasks;
using ProducingAPI.Core.Services.Entities.Interfaces.Tasks;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Tasks;

namespace ProducingAPI.Core.Services.Entities.Implementations.Tasks
{
    public class LinkService(ILinkRepository linkRepository) : ILinkService
    {
        private readonly ILinkRepository _linkRepository = linkRepository;

        public async Task<GetLinkDto> GetLinkByIdAsync(int linkId)
        {
            var link = await _linkRepository.GetByIdAsync(linkId) ??
                throw new Exception("Link not found");

            return new GetLinkDto
            {
                LinkId = link.LinkId,
                EntityId = link.EntityId,
                EntityType = link.EntityType,
                ShipmentId = link.ShipmentId,
                Account = link.Account
            };
        }

        public async Task<List<GetLinkDto>> GetAllLinksAsync()
        {
            var links = await _linkRepository.GetAllAsync();

            return links.Select(l => new GetLinkDto
            {
                LinkId = l.LinkId,
                EntityId = l.EntityId,
                EntityType = l.EntityType,
                ShipmentId = l.ShipmentId,
                Account = l.Account
            }).ToList();
        }

        public async Task<int> CreateLinkAsync(CreateLinkDto linkDto)
        {
            var link = new Link
            {
                EntityId = linkDto.EntityId,
                EntityType = linkDto.EntityType,
                ShipmentId = linkDto.ShipmentId,
                Account = linkDto.Account
            };

            await _linkRepository.AddAsync(link);

            return link.LinkId;
        }

        public async System.Threading.Tasks.Task UpdateLinkAsync(int linkId, UpdateLinkDto linkDto)
        {
            var link = await _linkRepository.GetByIdAsync(linkId) ??
                throw new Exception("Link not found");

            link.EntityId = linkDto.EntityId;
            link.EntityType = linkDto.EntityType;
            link.ShipmentId = linkDto.ShipmentId;
            link.Account = linkDto.Account;

            await _linkRepository.UpdateAsync(link);
        }

        public async System.Threading.Tasks.Task DeleteLinkAsync(int linkId)
        {
            await _linkRepository.DeleteAsync(linkId);
        }
    }
}
