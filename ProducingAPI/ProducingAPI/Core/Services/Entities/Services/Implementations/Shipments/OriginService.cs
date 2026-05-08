using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Origin;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class OriginService(IOriginRepository originRepository, IAddressService addressService) : IOriginService
    {
        private readonly IOriginRepository _originRepository = originRepository;
        private readonly IAddressService _addressService = addressService;

        public async Task<GetOriginDto> GetOriginByIdAsync(int originId)
        {
            var origin = await _originRepository.GetByIdAsync(originId);

            return origin == null
                ? throw new Exception("Origin not found")
                : new GetOriginDto
                {
                    OriginId = origin.OriginId,
                    Name = origin.Name,
                    TimeZone = origin.TimeZone,
                    AddressId = origin.AddressId
                };
        }

        public async Task<List<GetOriginDto>> GetAllOriginsAsync()
        {
            var origins = await _originRepository.GetAllAsync();

            return [.. origins.Select(o => new GetOriginDto
            {
                OriginId = o.OriginId,
                Name = o.Name,
                TimeZone = o.TimeZone,
                AddressId = o.AddressId
            })];
        }

        public async Task<int> CreateOriginAsync(CreateOriginDto originDto)
        {
            _ = await _addressService.GetAddressByIdAsync(originDto.AddressId) ??
                throw new Exception("Address not found");

            var origin = new Origin
            {
                Name = originDto.Name,
                TimeZone = originDto.TimeZone,
                AddressId = originDto.AddressId
            };

            await _originRepository.AddAsync(origin);

            return origin.OriginId;
        }

        public async Task UpdateOriginAsync(int originId, UpdateOriginDto originDto)
        {
            var origin = await _originRepository.GetByIdAsync(originId) ??
                throw new Exception("Origin not found");

            _ = await _addressService.GetAddressByIdAsync(originDto.AddressId) ??
                throw new Exception("Address not found");

            origin.Name = originDto.Name;
            origin.TimeZone = originDto.TimeZone;
            origin.AddressId = originDto.AddressId;

            await _originRepository.UpdateAsync(origin);
        }

        public async Task DeleteOriginAsync(int originId)
        {
            await _originRepository.DeleteAsync(originId);
        }
    }
}
