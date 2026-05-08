using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Fee;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Payments
{
    public interface IFeeService
    {
        Task<List<GetFeeDto>> GetAllFeesAsync();
        Task<GetFeeDto> GetFeeByIdAsync(int feeId);
        Task<int> CreateFeeAsync(CreateFeeDto feeDto);
        Task UpdateFeeAsync(int feeId, UpdateFeeDto feeDto);
        Task DeleteFeeAsync(int feeId);

        //Additional
        Task<ICollection<int>> GetFeeIdsByPaymentIdAsync(int paymentId);
        Task<List<GetFeeDto>> GetFeesByPaymentIdAsync(int paymentId);
    }
}
