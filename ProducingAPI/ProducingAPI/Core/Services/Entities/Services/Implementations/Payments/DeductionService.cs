using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Deduction;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Payments
{
    public class DeductionService(IDeductionRepository deductionRepository) : IDeductionService
    {
        private readonly IDeductionRepository _deductionRepository = deductionRepository;

        public async Task<GetDeductionDto> GetDeductionByIdAsync(int deductionId)
        {
            var deduction = await _deductionRepository.GetByIdAsync(deductionId) ??
                throw new Exception("Deduction not found");

            return new GetDeductionDto
            {
                DeductionId = deduction.DeductionId,
                Description = deduction.Description,
                Amount = deduction.Amount,
                Date = deduction.Date,
                IssueDate = deduction.IssueDate
            };
        }

        public async Task<List<GetDeductionDto>> GetAllDeductionsAsync()
        {
            var deductions = await _deductionRepository.GetAllAsync();

            return [.. deductions.Select(d => new GetDeductionDto
            {
                DeductionId = d.DeductionId,
                Description = d.Description,
                Amount = d.Amount,
                Date = d.Date,
                IssueDate = d.IssueDate
            })];
        }

        public async Task<int> CreateDeductionAsync(CreateDeductionDto deductionDto)
        {
            var deduction = new Deduction
            {
                Description = deductionDto.Description,
                Amount = deductionDto.Amount,
                Date = deductionDto.Date,
                IssueDate = deductionDto.IssueDate
            };

            await _deductionRepository.AddAsync(deduction);

            return deduction.DeductionId;
        }

        public async Task UpdateDeductionAsync(int deductionId, UpdateDeductionDto deductionDto)
        {
            var deduction = await _deductionRepository.GetByIdAsync(deductionId) ??
                throw new Exception("Deduction not found");

            deduction.Description = deductionDto.Description;
            deduction.Amount = deductionDto.Amount;
            deduction.Date = deductionDto.Date;
            deduction.IssueDate = deductionDto.IssueDate;

            await _deductionRepository.UpdateAsync(deduction);
        }

        public async Task DeleteDeductionAsync(int deductionId)
        {
            await _deductionRepository.DeleteAsync(deductionId);
        }
    }
}
