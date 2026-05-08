using ProducingAPI.Core.Domain.DTOs.Entities.Products.Attribute;
using ProducingAPI.Core.Domain.DTOs.Product_.Attribute;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products
{
    public class AttributeService(IAttributeRepository attributeRepository) : IAttributeService
    {
        private readonly IAttributeRepository _attributeRepository = attributeRepository;

        public async Task<GetAttributeDto> GetAttributeByIdAsync(int attributeId)
        {
            var attribute = await _attributeRepository.GetByIdAsync(attributeId);
            return attribute == null
                ? throw new Exception("Attribute not found")
                : new GetAttributeDto
                {
                    AttributeId = attribute.AttributeId,
                    Name = attribute.Name,
                    Value = attribute.Value
                };
        }

        public async Task<List<GetAttributeDto>> GetAllAttributesAsync()
        {
            var attributes = await _attributeRepository.GetAllAsync();
            return attributes.Select(a => new GetAttributeDto
            {
                AttributeId = a.AttributeId,
                Name = a.Name,
                Value = a.Value
            }).ToList();
        }

        public async Task CreateAttributeAsync(CreateAttributeDto attributeDto)
        {
            var attribute = new Domain.Entities.BusinessEntity.Products.Attribute
            {
                Name = attributeDto.Name,
                Value = attributeDto.Value
            };

            await _attributeRepository.AddAsync(attribute);
        }

        public async Task UpdateAttributeAsync(int attributeId, UpdateAttributeDto attributeDto)
        {
            var attribute = await _attributeRepository.GetByIdAsync(attributeId) ?? throw new Exception("Attribute not found");
            attribute.Name = attributeDto.Name;
            attribute.Value = attributeDto.Value;

            await _attributeRepository.UpdateAsync(attribute);
        }

        public async Task DeleteAttributeAsync(int attributeId)
        {
            await _attributeRepository.DeleteAsync(attributeId);
        }
    }
}
