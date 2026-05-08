using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Costs.CostLineItem;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Payments.Costs
{
    public interface ICostLineItemService
    {
        Task<List<GetCostLineItemDto>> GetAllCostLineItemsAsync();
        Task<GetCostLineItemDto> GetCostLineItemByIdAsync(int costLineItemId);
        Task<int> CreateCostLineItemAsync(CreateCostLineItemDto costLineItemDto);
        Task UpdateCostLineItemAsync(int costLineItemId, UpdateCostLineItemDto costLineItemDto);
        Task DeleteCostLineItemAsync(int costLineItemId);

        //Additional
        Task<ICollection<int>> GetCostLineItemIdsByCostIdAsync(int costId);
        Task<List<GetCostLineItemDto>> GetCostLineItemsByCostIdAsync(int costId);
    }
}
