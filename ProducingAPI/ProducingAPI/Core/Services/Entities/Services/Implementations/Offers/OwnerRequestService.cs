using ProducingAPI.Core.Domain.DTOs.Entities.Offer.OwnerRequest;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments.Costs;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers;

namespace ProducingAPI.Core.Services.Entities.Implementations.Offers
{
    public class OwnerRequestService(IOwnerRequestRepository ownerRequestRepository, ICostLineItemService costLineItemService) : IOwnerRequestService
    {
        private readonly IOwnerRequestRepository _ownerRequestRepository = ownerRequestRepository;
        private readonly ICostLineItemService _costLineItemService = costLineItemService;

        public async Task<GetOwnerRequestDto> GetOwnerRequestByIdAsync(int ownerRequestId)
        {
            var ownerRequest = await _ownerRequestRepository.GetByIdAsync(ownerRequestId)
                             ?? throw new Exception("OwnerRequest not found");

            //NOTE: nRound 2 kqyre
            //var costLineItemIds = await _costLineItemService.GetCostLineItemIdsByOwnerRequestIdAsync(ownerRequestId);

            return new GetOwnerRequestDto
            {
                OwnerRequestId = ownerRequest.OwnerRequestId,
                Amount = ownerRequest.Amount,
                LastUpdatedOn = ownerRequest.LastUpdatedOn,
                //CostLineItemIds = costLineItemIds
            };
        }

        public async Task<List<GetOwnerRequestDto>> GetAllOwnerRequestsAsync()
        {
            var ownerRequests = await _ownerRequestRepository.GetAllAsync();

            var ownerRequestDtos = new List<GetOwnerRequestDto>();

            foreach (var ownerRequest in ownerRequests)
            {
                //NOTE: n Round 2 kqyre
                //var costLineItemIds = await _costLineItemService.GetCostLineItemIdsByOwnerRequestIdAsync(ownerRequest.OwnerRequestId);

                ownerRequestDtos.Add(new GetOwnerRequestDto
                {
                    OwnerRequestId = ownerRequest.OwnerRequestId,
                    Amount = ownerRequest.Amount,
                    LastUpdatedOn = ownerRequest.LastUpdatedOn,
                    //CostLineItemIds = costLineItemIds
                });
            }

            return ownerRequestDtos;
        }

        public async Task<int> CreateOwnerRequestAsync(CreateOwnerRequestDto ownerRequestDto)
        {
            //NOTE: Review a duhet mu kriju kjo ktu
            //var costLineItems = new List<CostLineItem>();
            //foreach (var costLineItemId in ownerRequestDto.CostLineItemIds)
            //{
            //    var costLineItem = await _costLineItemService.GetCostLineItemByIdAsync(costLineItemId) ??
            //        throw new Exception("CostLineItem not found");
            //    costLineItems.Add(costLineItem);
            //}

            var ownerRequest = new OwnerRequest
            {
                Amount = ownerRequestDto.Amount,
                LastUpdatedOn = ownerRequestDto.LastUpdatedOn,
                //CostLineItems = costLineItems
            };

            await _ownerRequestRepository.AddAsync(ownerRequest);

            return ownerRequest.OwnerRequestId;
        }

        public async Task UpdateOwnerRequestAsync(int ownerRequestId, UpdateOwnerRequestDto ownerRequestDto)
        {
            var ownerRequest = await _ownerRequestRepository.GetByIdAsync(ownerRequestId) ??
                throw new Exception("OwnerRequest not found");

            //NOTE: Review masanej nround 2
            //var costLineItems = new List<CostLineItem>();
            //foreach (var costLineItemId in ownerRequestDto.CostLineItemIds)
            //{
            //    var costLineItem = await _costLineItemService.GetCostLineItemByIdAsync(costLineItemId) ??
            //        throw new Exception("CostLineItem not found");
            //    costLineItems.Add(costLineItem);
            //}

            ownerRequest.Amount = ownerRequestDto.Amount;
            ownerRequest.LastUpdatedOn = ownerRequestDto.LastUpdatedOn;
            //ownerRequest.CostLineItems = costLineItems;

            await _ownerRequestRepository.UpdateAsync(ownerRequest);
        }

        public async Task DeleteOwnerRequestAsync(int ownerRequestId)
        {
            await _ownerRequestRepository.DeleteAsync(ownerRequestId);
        }
    }
}
