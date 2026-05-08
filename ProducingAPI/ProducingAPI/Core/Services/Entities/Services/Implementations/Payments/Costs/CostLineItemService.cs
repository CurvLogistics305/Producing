using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Costs.CostLineItem;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments.Costs;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments.Costs;
using ProducingAPI.Infrastructure.Extensions.Helpers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments.Costs;

namespace ProducingAPI.Core.Services.Entities.Implementations.Payments.Costs
{
    public class CostLineItemService(ICostLineItemRepository costLineItemRepository, CostHelper costHelper) : ICostLineItemService
    {
        private readonly ICostLineItemRepository _costLineItemRepository = costLineItemRepository;
        private readonly CostHelper _costHelper = costHelper;

        public async Task<GetCostLineItemDto> GetCostLineItemByIdAsync(int costLineItemId)
        {
            var costLineItem = await _costLineItemRepository.GetByIdAsync(costLineItemId) ??
                throw new Exception("CostLineItem not found");

            return new GetCostLineItemDto
            {
                CostLineItemId = costLineItem.CostLineItemId,
                Type = costLineItem.Type,
                Code = costLineItem.Code,
                RateQualifier = costLineItem.RateQualifier,
                Amount = costLineItem.Amount,
                Qty = costLineItem.Qty,
                Price = costLineItem.Price,
                Billable = costLineItem.Billable,
                Notes = costLineItem.Notes,
                CostId = costLineItem.CostId
            };
        }

        public async Task<List<GetCostLineItemDto>> GetAllCostLineItemsAsync()
        {
            var costLineItems = await _costLineItemRepository.GetAllAsync();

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

        public async Task<int> CreateCostLineItemAsync(CreateCostLineItemDto costLineItemDto)
        {
            // Validate cost existence via helper
            var cost = await _costHelper.GetCostByIdAsync(costLineItemDto.CostId);

            var costLineItem = new CostLineItem
            {
                Type = costLineItemDto.Type,
                Code = costLineItemDto.Code,
                RateQualifier = costLineItemDto.RateQualifier,
                Amount = costLineItemDto.Amount,
                Qty = costLineItemDto.Qty,
                Price = costLineItemDto.Price,
                Billable = costLineItemDto.Billable,
                Notes = costLineItemDto.Notes,
                CostId = cost.CostId
            };

            await _costLineItemRepository.AddAsync(costLineItem);
            return costLineItem.CostLineItemId;
        }

        public async Task UpdateCostLineItemAsync(int costLineItemId, UpdateCostLineItemDto costLineItemDto)
        {
            var costLineItem = await _costLineItemRepository.GetByIdAsync(costLineItemId) ??
                throw new Exception("CostLineItem not found");

            costLineItem.Type = costLineItemDto.Type;
            costLineItem.Code = costLineItemDto.Code;
            costLineItem.RateQualifier = costLineItemDto.RateQualifier;
            costLineItem.Amount = costLineItemDto.Amount;
            costLineItem.Qty = costLineItemDto.Qty;
            costLineItem.Price = costLineItemDto.Price;
            costLineItem.Billable = costLineItemDto.Billable;
            costLineItem.Notes = costLineItemDto.Notes;

            await _costLineItemRepository.UpdateAsync(costLineItem);
        }

        public async Task DeleteCostLineItemAsync(int costLineItemId)
        {
            await _costLineItemRepository.DeleteAsync(costLineItemId);
        }

        public async Task<ICollection<int>> GetCostLineItemIdsByCostIdAsync(int costId)
        {
            return await _costHelper.GetCostLineItemIdsByCostIdAsync(costId);
        }

        public async Task<List<GetCostLineItemDto>> GetCostLineItemsByCostIdAsync(int costId)
        {
            return await _costHelper.GetCostLineItemsByCostIdAsync(costId);
        }
    }
}
//Additional
//public async Task<ICollection<int>> GetCostLineItemIdsByCostIdAsync(int costId)
//{
//    var costLineItems = await _costLineItemRepository.GetByCostIdAsync(costId);

//    return costLineItems.Select(cli => cli.CostLineItemId).ToList();
//}

//public async Task<List<GetCostLineItemDto>> GetCostLineItemsByCostIdAsync(int costId)
//{
//    var costLineItems = await _costLineItemRepository.GetByCostIdAsync(costId);
//    return costLineItems.Select(cli => new GetCostLineItemDto
//    {
//        CostLineItemId = cli.CostLineItemId,
//        Type = cli.Type,
//        Code = cli.Code,
//        RateQualifier = cli.RateQualifier,
//        Amount = cli.Amount,
//        Qty = cli.Qty,
//        Price = cli.Price,
//        Billable = cli.Billable,
//        Notes = cli.Notes,
//        CostId = cli.CostId
//    }).ToList();
//}
