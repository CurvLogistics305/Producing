using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Margin;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Payments
{
    public class MarginService(IMarginRepository marginRepository) : IMarginService
    {
        private readonly IMarginRepository _marginRepository = marginRepository;

        public async Task<GetMarginDto> GetMarginByIdAsync(int marginId)
        {
            var margin = await _marginRepository.GetByIdAsync(marginId) ??
                throw new Exception("Margin not found");

            return new GetMarginDto
            {
                MarginId = margin.MarginId,
                TotalReceivableAmount = margin.TotalReceivableAmount,
                TotalPayableAmount = margin.TotalPayableAmount,
                Amount = margin.Amount,
                Value = margin.Value
            };
        }

        public async Task<List<GetMarginDto>> GetAllMarginsAsync()
        {
            var margins = await _marginRepository.GetAllAsync();
            return margins.Select(m => new GetMarginDto
            {
                MarginId = m.MarginId,
                TotalReceivableAmount = m.TotalReceivableAmount,
                TotalPayableAmount = m.TotalPayableAmount,
                Amount = m.Amount,
                Value = m.Value
            }).ToList();
        }

        public async Task<int> CreateMarginAsync(CreateMarginDto marginDto)
        {
            var margin = new Margin
            {
                TotalReceivableAmount = marginDto.TotalReceivableAmount,
                TotalPayableAmount = marginDto.TotalPayableAmount,
                Amount = marginDto.Amount,
                Value = marginDto.Value
            };

            await _marginRepository.AddAsync(margin);

            return margin.MarginId;
        }

        public async Task UpdateMarginAsync(int marginId, UpdateMarginDto marginDto)
        {
            var margin = await _marginRepository.GetByIdAsync(marginId) ??
                throw new Exception("Margin not found");

            margin.TotalReceivableAmount = marginDto.TotalReceivableAmount;
            margin.TotalPayableAmount = marginDto.TotalPayableAmount;
            margin.Amount = marginDto.Amount;
            margin.Value = marginDto.Value;

            await _marginRepository.UpdateAsync(margin);
        }

        public async Task DeleteMarginAsync(int marginId)
        {
            await _marginRepository.DeleteAsync(marginId);
        }
    }
}
