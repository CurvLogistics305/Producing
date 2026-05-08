using ProducingAPI.Core.Domain.DTOs.Entities.Orders.FlexAttribute.Field;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.Flexes;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders.Flexes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders.Flexes;

namespace ProducingAPI.Core.Services.Entities.Implementations.Orders.Flexes
{
    public class FieldService(IFieldRepository fieldRepository) : IFieldService
    {
        private readonly IFieldRepository _fieldRepository = fieldRepository;

        public async Task<GetFieldDto> GetFieldByIdAsync(int fieldId)
        {
            var field = await _fieldRepository.GetByIdAsync(fieldId) ?? throw new Exception("Field not found");

            return new GetFieldDto
            {
                FieldId = field.FieldId,
                Key = field.Key,
                Name = field.Name,
                Scope = field.Scope,
                Type = field.Type,
                Shareable = field.Shareable,
                Filterable = field.Filterable,
                IsMultiUse = field.IsMultiUse
            };
        }

        public async Task<List<GetFieldDto>> GetAllFieldsAsync()
        {
            var fields = await _fieldRepository.GetAllAsync();

            return fields.Select(f => new GetFieldDto
            {
                FieldId = f.FieldId,
                Key = f.Key,
                Name = f.Name,
                Scope = f.Scope,
                Type = f.Type,
                Shareable = f.Shareable,
                Filterable = f.Filterable,
                IsMultiUse = f.IsMultiUse
            }).ToList();
        }

        public async Task<int> CreateFieldAsync(CreateFieldDto fieldDto)
        {
            var field = new Field
            {
                Key = fieldDto.Key,
                Name = fieldDto.Name,
                Scope = fieldDto.Scope,
                Type = fieldDto.Type,
                Shareable = fieldDto.Shareable,
                Filterable = fieldDto.Filterable,
                IsMultiUse = fieldDto.IsMultiUse
            };

            await _fieldRepository.AddAsync(field);

            return field.FieldId;
        }

        public async Task UpdateFieldAsync(int fieldId, UpdateFieldDto fieldDto)
        {
            var field = await _fieldRepository.GetByIdAsync(fieldId) ?? throw new Exception("Field not found");

            field.Key = fieldDto.Key;
            field.Name = fieldDto.Name;
            field.Scope = fieldDto.Scope;
            field.Type = fieldDto.Type;
            field.Shareable = fieldDto.Shareable;
            field.Filterable = fieldDto.Filterable;
            field.IsMultiUse = fieldDto.IsMultiUse;

            await _fieldRepository.UpdateAsync(field);
        }

        public async Task DeleteFieldAsync(int fieldId)
        {
            await _fieldRepository.DeleteAsync(fieldId);
        }
    }
}
