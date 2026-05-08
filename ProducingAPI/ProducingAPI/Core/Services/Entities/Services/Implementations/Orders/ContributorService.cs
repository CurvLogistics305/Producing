using ProducingAPI.Core.Domain.DTOs.Entities.Orders.Contributor;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.Implementations.Orders
{
    public class ContributorService(IContributorRepository contributorRepository) : IContributorService
    {
        private readonly IContributorRepository _contributorRepository = contributorRepository;

        public async Task<GetContributorDto> GetContributorByIdAsync(int contributorId)
        {
            var contributor = await _contributorRepository.GetByIdAsync(contributorId) ?? throw new Exception("Contributor not found");

            return new GetContributorDto
            {
                ContributorId = contributor.ContributorId,
                Name = contributor.Name,
                Title = contributor.Title
            };
        }

        public async Task<List<GetContributorDto>> GetAllContributorsAsync()
        {
            var contributors = await _contributorRepository.GetAllAsync();

            return contributors.Select(c => new GetContributorDto
            {
                ContributorId = c.ContributorId,
                Name = c.Name,
                Title = c.Title
            }).ToList();
        }

        public async Task<int> CreateContributorAsync(CreateContributorDto contributorDto)
        {
            var contributor = new Contributor
            {
                Name = contributorDto.Name,
                Title = contributorDto.Title
            };

            await _contributorRepository.AddAsync(contributor);

            return contributor.ContributorId;
        }

        public async Task UpdateContributorAsync(int contributorId, UpdateContributorDto contributorDto)
        {
            var contributor = await _contributorRepository.GetByIdAsync(contributorId) ?? throw new Exception("Contributor not found");

            contributor.Name = contributorDto.Name;
            contributor.Title = contributorDto.Title;

            await _contributorRepository.UpdateAsync(contributor);
        }

        public async Task DeleteContributorAsync(int contributorId)
        {
            await _contributorRepository.DeleteAsync(contributorId);
        }
    }
}
