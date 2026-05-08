using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Fee;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Payments
{
    public class FeeService(IFeeRepository feeRepository) : IFeeService
    {
        private readonly IFeeRepository _feeRepository = feeRepository;

        public async Task<GetFeeDto> GetFeeByIdAsync(int feeId)
        {
            var fee = await _feeRepository.GetByIdAsync(feeId) ??
                throw new Exception("Fee not found");

            return new GetFeeDto
            {
                FeeId = fee.FeeId,
                Name = fee.Name,
                Value = fee.Value,
                PaymentId = fee.PaymentId
            };
        }

        public async Task<List<GetFeeDto>> GetAllFeesAsync()
        {
            var fees = await _feeRepository.GetAllAsync();

            return fees.Select(f => new GetFeeDto
            {
                FeeId = f.FeeId,
                Name = f.Name,
                Value = f.Value,
                PaymentId = f.PaymentId
            }).ToList();
        }

        public async Task<int> CreateFeeAsync(CreateFeeDto feeDto)
        {
            var fee = new Fee
            {
                Name = feeDto.Name,
                Value = feeDto.Value,
                PaymentId = feeDto.PaymentId
            };

            await _feeRepository.AddAsync(fee);

            return fee.FeeId;
        }

        public async Task UpdateFeeAsync(int feeId, UpdateFeeDto feeDto)
        {
            var fee = await _feeRepository.GetByIdAsync(feeId) ??
                throw new Exception("Fee not found");

            fee.Name = feeDto.Name;
            fee.Value = feeDto.Value;
            fee.PaymentId = feeDto.PaymentId;

            await _feeRepository.UpdateAsync(fee);
        }

        public async Task DeleteFeeAsync(int feeId)
        {
            await _feeRepository.DeleteAsync(feeId);
        }

        //Additional
        public async Task<ICollection<int>> GetFeeIdsByPaymentIdAsync(int paymentId)
        {
            var fees = await _feeRepository.GetByPaymentIdAsync(paymentId);

            return fees.Select(f => f.FeeId).ToList();
        }

        public async Task<List<GetFeeDto>> GetFeesByPaymentIdAsync(int paymentId)
        {
            var fees = await _feeRepository.GetByPaymentIdAsync(paymentId);

            return fees.Select(f => new GetFeeDto
            {
                FeeId = f.FeeId,
                Name = f.Name,
                Value = f.Value,
                PaymentId = f.PaymentId
            }).ToList();
        }
    }
}
