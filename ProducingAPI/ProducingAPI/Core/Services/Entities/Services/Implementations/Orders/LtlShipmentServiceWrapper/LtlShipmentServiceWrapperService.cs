using ProducingAPI.Core.Domain.DTOs.Entities.Orders.LtlShipmentServiceWrapper;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders.LtlShipmentServiceWrapper;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders.LtlShipmentServiceWrapper;
using LtlSSW = ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.LtlShipmentServiceWrapper.LtlShipmentServiceWrapper;

namespace ProducingAPI.Core.Services.Entities.Implementations.Orders.LtlShipmentServiceWrapper
{
    public class LtlShipmentServiceWrapperService(ILtlShipmentServiceWrapperRepository ltlShipmentServiceWrapperRepository) : ILtlShipmentServiceWrapperService
    {
        private readonly ILtlShipmentServiceWrapperRepository _ltlShipmentServiceWrapperRepository = ltlShipmentServiceWrapperRepository;

        public async Task<GetLtlShipmentServiceWrapperDto> GetLtlShipmentServiceWrapperByIdAsync(int ltlShipmentServiceWrapperId)
        {
            var ltlShipmentServiceWrapper = await _ltlShipmentServiceWrapperRepository.GetByIdAsync(ltlShipmentServiceWrapperId) ??
                throw new Exception("LtlShipmentServiceWrapper not found");

            return new GetLtlShipmentServiceWrapperDto
            {
                LtlShipmentServiceWrapperId = ltlShipmentServiceWrapper.LtlShipmentServiceWrapperId,
                LtlShipmentService = ltlShipmentServiceWrapper.LtlShipmentService,
                Operation = ltlShipmentServiceWrapper.Operation
            };
        }

        public async Task<List<GetLtlShipmentServiceWrapperDto>> GetAllLtlShipmentServiceWrappersAsync()
        {
            var ltlShipmentServiceWrappers = await _ltlShipmentServiceWrapperRepository.GetAllAsync();

            return [.. ltlShipmentServiceWrappers.Select(l => new GetLtlShipmentServiceWrapperDto
            {
                LtlShipmentServiceWrapperId = l.LtlShipmentServiceWrapperId,
                LtlShipmentService = l.LtlShipmentService,
                Operation = l.Operation
            })];
        }

        public async Task<int> CreateLtlShipmentServiceWrapperAsync(CreateLtlShipmentServiceWrapperDto ltlShipmentServiceWrapperDto)
        {
            var ltlShipmentServiceWrapper = new LtlSSW
            {
                LtlShipmentService = ltlShipmentServiceWrapperDto.LtlShipmentService,
                Operation = ltlShipmentServiceWrapperDto.Operation
            };

            await _ltlShipmentServiceWrapperRepository.AddAsync(ltlShipmentServiceWrapper);

            return ltlShipmentServiceWrapper.LtlShipmentServiceWrapperId;
        }

        public async Task UpdateLtlShipmentServiceWrapperAsync(int ltlShipmentServiceWrapperId, UpdateLtlShipmentServiceWrapperDto ltlShipmentServiceWrapperDto)
        {
            var ltlShipmentServiceWrapper = await _ltlShipmentServiceWrapperRepository.GetByIdAsync(ltlShipmentServiceWrapperId) ??
                throw new Exception("LtlShipmentServiceWrapper not found");

            ltlShipmentServiceWrapper.LtlShipmentService = ltlShipmentServiceWrapperDto.LtlShipmentService;
            ltlShipmentServiceWrapper.Operation = ltlShipmentServiceWrapperDto.Operation;

            await _ltlShipmentServiceWrapperRepository.UpdateAsync(ltlShipmentServiceWrapper);
        }

        public async Task DeleteLtlShipmentServiceWrapperAsync(int ltlShipmentServiceWrapperId)
        {
            await _ltlShipmentServiceWrapperRepository.DeleteAsync(ltlShipmentServiceWrapperId);
        }
    }
}
