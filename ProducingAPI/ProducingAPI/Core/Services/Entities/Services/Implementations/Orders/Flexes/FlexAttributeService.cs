using ProducingAPI.Core.Domain.DTOs.Entities.Orders.FlexAttribute;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.Flexes;
using ProducingAPI.Core.Services.Entities.Interfaces.Accounts;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders.Flexes;
using ProducingAPI.Core.Services.Entities.LookUps.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders.Flexes;

namespace ProducingAPI.Core.Services.Entities.Implementations.Orders.Flexes
{
    public class FlexAttributeService(
            IFlexAttributeRepository flexAttributeRepository,
            IFieldService fieldService,
            IAccountService accountService,
            IOrderLookupService orderLookupService) : IFlexAttributeService
    {
        private readonly IFlexAttributeRepository _flexAttributeRepository = flexAttributeRepository;
        private readonly IFieldService _fieldService = fieldService;
        private readonly IAccountService _accountService = accountService;
        private readonly IOrderLookupService _orderLookupService = orderLookupService;

        public async Task<GetFlexAttributeDto> GetFlexAttributeByIdAsync(int flexAttributeId)
        {
            var flexAttribute = await _flexAttributeRepository.GetByIdAsync(flexAttributeId) ?? throw new Exception("FlexAttribute not found");

            return new GetFlexAttributeDto
            {
                FlexAttributeId = flexAttribute.FlexAttributeId,
                Type = flexAttribute.Type,
                Active = flexAttribute.Active,
                Value = flexAttribute.Value,
                FieldId = flexAttribute.FieldId,
                AccountId = flexAttribute.AccountId,
                OrderId = flexAttribute.OrderId
            };
        }

        public async Task<List<GetFlexAttributeDto>> GetAllFlexAttributesAsync()
        {
            var flexAttributes = await _flexAttributeRepository.GetAllAsync();

            return [.. flexAttributes.Select(f => new GetFlexAttributeDto
            {
                FlexAttributeId = f.FlexAttributeId,
                Type = f.Type,
                Active = f.Active,
                Value = f.Value,
                FieldId = f.FieldId,
                AccountId = f.AccountId,
                OrderId = f.OrderId
            })];
        }

        public async Task<int> CreateFlexAttributeAsync(CreateFlexAttributeDto flexAttributeDto)
        {
            _ = await _fieldService.GetFieldByIdAsync(flexAttributeDto.FieldId);
            _ = await _accountService.GetAccountByIdAsync(flexAttributeDto.AccountId);

            if (flexAttributeDto.OrderId.HasValue)
                _ = await _orderLookupService.OrderExistsAsync(flexAttributeDto.OrderId.Value);

            var flexAttribute = new FlexAttribute
            {
                Type = flexAttributeDto.Type,
                Active = flexAttributeDto.Active,
                Value = flexAttributeDto.Value,
                FieldId = flexAttributeDto.FieldId,
                AccountId = flexAttributeDto.AccountId,
                OrderId = flexAttributeDto.OrderId
            };

            await _flexAttributeRepository.AddAsync(flexAttribute);

            return flexAttribute.FlexAttributeId;
        }

        public async Task UpdateFlexAttributeAsync(int flexAttributeId, UpdateFlexAttributeDto flexAttributeDto)
        {
            var flexAttribute = await _flexAttributeRepository.GetByIdAsync(flexAttributeId) ?? throw new Exception("FlexAttribute not found");

            _ = await _fieldService.GetFieldByIdAsync(flexAttributeDto.FieldId);
            _ = await _accountService.GetAccountByIdAsync(flexAttributeDto.AccountId);

            if (flexAttributeDto.OrderId.HasValue)
                _ = await _orderLookupService.OrderExistsAsync(flexAttributeDto.OrderId.Value);

            flexAttribute.Type = flexAttributeDto.Type;
            flexAttribute.Active = flexAttributeDto.Active;
            flexAttribute.Value = flexAttributeDto.Value;
            flexAttribute.FieldId = flexAttributeDto.FieldId;
            flexAttribute.AccountId = flexAttributeDto.AccountId;
            flexAttribute.OrderId = flexAttributeDto.OrderId;

            await _flexAttributeRepository.UpdateAsync(flexAttribute);
        }

        public async Task DeleteFlexAttributeAsync(int flexAttributeId)
        {
            await _flexAttributeRepository.DeleteAsync(flexAttributeId);
        }
    }
}
