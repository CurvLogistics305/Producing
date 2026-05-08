using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Costs.CostLineItem;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments.Costs;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments.Costs;

namespace ProducingAPI.Infrastructure.Extensions.Helpers
{
    public class CostHelper(ICostRepository costRepository, ICostLineItemRepository costLineItemRepository)
    {
        private readonly ICostRepository _costRepository = costRepository;
        private readonly ICostLineItemRepository _costLineItemRepository = costLineItemRepository;

        public async Task<ICollection<int>> GetCostLineItemIdsByCostIdAsync(int costId)
        {
            var costLineItems = await _costLineItemRepository.GetByCostIdAsync(costId);
            return [.. costLineItems.Select(cli => cli.CostLineItemId)];
        }

        public async Task<List<GetCostLineItemDto>> GetCostLineItemsByCostIdAsync(int costId)
        {
            var costLineItems = await _costLineItemRepository.GetByCostIdAsync(costId);
            return [.. costLineItems.Select(cli => new GetCostLineItemDto
            {
                CostLineItemId = cli.CostLineItemId,
                Type = cli.Type,
                Code = cli.Code,
                RateQualifier = cli.RateQualifier,
                Amount = cli.Amount,
                Qty = cli.Qty,
                Price = cli.Price,
                Billable = cli.Billable,
                Notes = cli.Notes,
                CostId = cli.CostId
            })];
        }

        public async Task<Cost> GetCostByIdAsync(int costId)
        {
            var cost = await _costRepository.GetByIdAsync(costId) ?? throw new Exception("Cost not found");
            return cost;
        }
    }
}
