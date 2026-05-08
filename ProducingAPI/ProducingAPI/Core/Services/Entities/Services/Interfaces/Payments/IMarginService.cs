using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Margin;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Payments
{
    public interface IMarginService
    {
        Task<List<GetMarginDto>> GetAllMarginsAsync();
        Task<GetMarginDto> GetMarginByIdAsync(int marginId);
        Task<int> CreateMarginAsync(CreateMarginDto marginDto);
        Task UpdateMarginAsync(int marginId, UpdateMarginDto marginDto);
        Task DeleteMarginAsync(int marginId);
    }
}
