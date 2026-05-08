using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Costs;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments.Costs;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments.Costs;
using ProducingAPI.Infrastructure.Extensions.Helpers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments.Costs;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Payments.Costs
{
    public class CostService(ICostRepository costRepository, CostHelper costHelper) : ICostService
    {
        private readonly ICostRepository _costRepository = costRepository;
        private readonly CostHelper _costHelper = costHelper;

        public async Task<GetCostDto> GetCostByIdAsync(int costId)
        {
            var cost = await _costHelper.GetCostByIdAsync(costId);

            var costLineItemIds = await _costHelper.GetCostLineItemIdsByCostIdAsync(costId);

            return new GetCostDto
            {
                CostId = cost.CostId,
                Type = cost.Type,
                Notes = cost.Notes,
                SubTotal = cost.SubTotal,
                //TotalTax = cost.TotalTax,
                Amount = cost.Amount,
                TotalAmount = cost.TotalAmount,
                Billable = cost.Billable,
                Description = cost.Description,
                CostLineItemIds = costLineItemIds
            };
        }

        public async Task<List<GetCostDto>> GetAllCostsAsync()
        {
            var costs = await _costRepository.GetAllAsync();

            var costDtos = new List<GetCostDto>();
            foreach (var cost in costs)
            {
                var costLineItemIds = await _costHelper.GetCostLineItemIdsByCostIdAsync(cost.CostId);

                costDtos.Add(new GetCostDto
                {
                    CostId = cost.CostId,
                    Type = cost.Type,
                    Notes = cost.Notes,
                    SubTotal = cost.SubTotal,
                    //TotalTax = cost.TotalTax,
                    Amount = cost.Amount,
                    TotalAmount = cost.TotalAmount,
                    Billable = cost.Billable,
                    Description = cost.Description,
                    CostLineItemIds = costLineItemIds
                });
            }

            return costDtos;
        }

        public async Task<int> CreateCostAsync(CreateCostDto costDto)
        {
            var cost = new Cost
            {
                Type = costDto.Type,
                Notes = costDto.Notes,
                SubTotal = costDto.SubTotal,
                //TotalTax = costDto.TotalTax,
                Amount = costDto.Amount,
                TotalAmount = costDto.TotalAmount,
                Billable = costDto.Billable,
                Description = costDto.Description
            };

            await _costRepository.AddAsync(cost);

            return cost.CostId;
        }

        public async Task UpdateCostAsync(int costId, UpdateCostDto costDto)
        {
            var cost = await _costRepository.GetByIdAsync(costId) ?? throw new Exception("Cost not found");

            cost.Type = costDto.Type;
            cost.Notes = costDto.Notes;
            cost.SubTotal = costDto.SubTotal;
            //cost.TotalTax = costDto.TotalTax;
            cost.Amount = costDto.Amount;
            cost.TotalAmount = costDto.TotalAmount;
            cost.Billable = costDto.Billable;
            cost.Description = costDto.Description;

            await _costRepository.UpdateAsync(cost);
        }

        public async Task DeleteCostAsync(int costId)
        {
            await _costRepository.DeleteAsync(costId);
        }
    }
}
