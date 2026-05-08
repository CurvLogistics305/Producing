using ProducingAPI.Core.Domain.DTOs.Entities.Factor;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Factors
{
    public interface IFactorService
    {
        Task<int> CreateFactorAsync(CreateFactorDto factorDto);
        Task DeleteFactorAsync(int factorId);
        Task<List<GetFactorDto>> GetAllFactorsAsync();
        Task<GetFactorDto> GetFactorByIdAsync(int factorId);
        Task UpdateFactorAsync(int factorId, UpdateFactorDto factorDto);
    }
}
