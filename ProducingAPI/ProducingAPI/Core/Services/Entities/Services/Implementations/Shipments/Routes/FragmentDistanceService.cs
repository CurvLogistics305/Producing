using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.FragmentDistance;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Routes
{
    public class FragmentDistanceService(IFragmentDistanceRepository fragmentDistanceRepository) : IFragmentDistanceService
    {
        private readonly IFragmentDistanceRepository _fragmentDistanceRepository = fragmentDistanceRepository;

        public async Task<GetFragmentDistanceDto> GetFragmentDistanceByIdAsync(int fragmentDistanceId)
        {
            var fragmentDistance = await _fragmentDistanceRepository.GetByIdAsync(fragmentDistanceId);

            return fragmentDistance == null
                ? throw new Exception("FragmentDistance not found")
                : new GetFragmentDistanceDto
                {
                    FragmentDistanceId = fragmentDistance.FragmentDistanceId,
                    Value = fragmentDistance.Value,
                    Units = fragmentDistance.Units
                };
        }

        public async Task<List<GetFragmentDistanceDto>> GetAllFragmentDistancesAsync()
        {
            var fragmentDistances = await _fragmentDistanceRepository.GetAllAsync();

            return fragmentDistances.Select(fd => new GetFragmentDistanceDto
            {
                FragmentDistanceId = fd.FragmentDistanceId,
                Value = fd.Value,
                Units = fd.Units
            }).ToList();
        }

        public async Task<int> CreateFragmentDistanceAsync(CreateFragmentDistanceDto fragmentDistanceDto)
        {
            var fragmentDistance = new FragmentDistance
            {
                Value = fragmentDistanceDto.Value,
                Units = fragmentDistanceDto.Units
            };

            await _fragmentDistanceRepository.AddAsync(fragmentDistance);

            return fragmentDistance.FragmentDistanceId;
        }

        public async Task UpdateFragmentDistanceAsync(int fragmentDistanceId, UpdateFragmentDistanceDto fragmentDistanceDto)
        {
            var fragmentDistance = await _fragmentDistanceRepository.GetByIdAsync(fragmentDistanceId) ??
                throw new Exception("FragmentDistance not found");

            fragmentDistance.Value = fragmentDistanceDto.Value;
            fragmentDistance.Units = fragmentDistanceDto.Units;

            await _fragmentDistanceRepository.UpdateAsync(fragmentDistance);
        }

        public async Task DeleteFragmentDistanceAsync(int fragmentDistanceId)
        {
            await _fragmentDistanceRepository.DeleteAsync(fragmentDistanceId);
        }
    }
}
