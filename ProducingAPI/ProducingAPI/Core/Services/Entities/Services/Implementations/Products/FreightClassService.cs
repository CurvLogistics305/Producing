using ProducingAPI.Core.Domain.DTOs.Entities.Products.FreightClass;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products
{
    public class FreightClassService(IFreightClassRepository freightClassRepository) : IFreightClassService
    {
        private readonly IFreightClassRepository _freightClassRepository = freightClassRepository;

        public async Task<GetFreightClassDto> GetFreightClassByIdAsync(int freightClassId)
        {
            var freightClass = await _freightClassRepository.GetByIdAsync(freightClassId) ??
                throw new Exception("FreightClass not found");

            return new GetFreightClassDto
            {
                FreightClassId = freightClass.FreightClassId,
                Key = freightClass.Key,
                Value = freightClass.Value
            };
        }

        public async Task<List<GetFreightClassDto>> GetAllFreightClassesAsync()
        {
            var freightClasses = await _freightClassRepository.GetAllAsync();

            return freightClasses.Select(fc => new GetFreightClassDto
            {
                FreightClassId = fc.FreightClassId,
                Key = fc.Key,
                Value = fc.Value
            }).ToList();
        }

        public async Task<int> CreateFreightClassAsync(CreateFreightClassDto freightClassDto)
        {
            var freightClass = new FreightClass
            {
                Key = freightClassDto.Key,
                Value = freightClassDto.Value
            };

            await _freightClassRepository.AddAsync(freightClass);

            return freightClass.FreightClassId;
        }

        public async Task UpdateFreightClassAsync(int freightClassId, UpdateFreightClassDto freightClassDto)
        {
            var freightClass = await _freightClassRepository.GetByIdAsync(freightClassId) ??
                throw new Exception("FreightClass not found");

            freightClass.Key = freightClassDto.Key;
            freightClass.Value = freightClassDto.Value;

            await _freightClassRepository.UpdateAsync(freightClass);
        }

        public async Task DeleteFreightClassAsync(int freightClassId)
        {
            await _freightClassRepository.DeleteAsync(freightClassId);
        }
    }
}
