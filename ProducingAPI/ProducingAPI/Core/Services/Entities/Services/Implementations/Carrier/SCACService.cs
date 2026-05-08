using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.SCAC;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Services.Entities.Interfaces.Carriers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Carriers;

namespace ProducingAPI.Core.Services.Entities.Implementations.Carrier
{
    public class SCACService(ISCACRepository scacRepository) : ISCACService
    {
        private readonly ISCACRepository _scacRepository = scacRepository;

        public async Task<GetScacDto> GetScacByIdAsync(string scacId)
        {
            var scac = await _scacRepository.GetByIdAsync(scacId);

            return new GetScacDto
            {
                ScacId = scac.ScacId,
                ScacCode = scac.ScacCode,
                Deleted = scac.Deleted,
                Active = scac.Active,
                CreatedOn = scac.CreatedOn,
                LastUpdatedOn = scac.LastUpdatedOn
            };
        }

        public async Task<List<GetScacDto>> GetAllScacsAsync()
        {
            var scacs = await _scacRepository.GetAllAsync();

            return scacs.Select(scac => new GetScacDto
            {
                ScacId = scac.ScacId,
                ScacCode = scac.ScacCode,
                Deleted = scac.Deleted,
                Active = scac.Active,
                CreatedOn = scac.CreatedOn,
                LastUpdatedOn = scac.LastUpdatedOn
            }).ToList();
        }

        public async Task<string> CreateScacAsync(CreateScacDto scacDto)
        {
            var scac = new Scac
            {
                ScacId = Guid.NewGuid().ToString(),  // Generate a unique ID
                ScacCode = scacDto.ScacCode,
                Active = scacDto.Active,
                CreatedOn = DateTime.UtcNow,
                LastUpdatedOn = DateTime.UtcNow
            };

            await _scacRepository.AddAsync(scac);

            return scac.ScacId;
        }

        public async Task UpdateScacAsync(string scacId, UpdateScacDto scacDto)
        {
            var scac = await _scacRepository.GetByIdAsync(scacId) ?? throw new Exception("SCAC not found");

            scac.ScacCode = scacDto.ScacCode;
            scac.Active = scacDto.Active;
            scac.Deleted = scacDto.Deleted;
            scac.LastUpdatedOn = DateTime.UtcNow;

            await _scacRepository.UpdateAsync(scac);
        }

        public async Task DeleteScacAsync(string scacId)
        {
            //NOTE: mos duhet me kthy ndeleted = true jo delete record
            await _scacRepository.DeleteAsync(scacId);
        }
    }
}
