using ProducingAPI.Core.Domain.DTOs.Entities.Load;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Loads;
using ProducingAPI.Core.Services.Entities.Interfaces;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations
{
    public class LoadService(ILoadRepository loadRepository,
            ICustomerService customerService,
            IShipmentService shipmentService) : ILoadService
    {
        private readonly ILoadRepository _loadRepository = loadRepository;
        private readonly ICustomerService _customerService = customerService;
        private readonly IShipmentService _shipmentService = shipmentService;

        public async Task<GetLoadDto> GetLoadByIdAsync(string loadId)
        {
            var load = await _loadRepository.GetByIdAsync(loadId);
            return load == null
                ? throw new Exception("Load not found")
                : new GetLoadDto
                {
                    LoadId = load.LoadId,
                    LoadReference = load.LoadReference,
                    LoadInfo = load.LoadInfo,
                    LoadGroup = load.LoadGroup,
                    CustomerId = load.CustomerId,
                    ShipmentId = load.ShipmentId
                };
        }

        public async Task<List<GetLoadDto>> GetAllLoadsAsync()
        {
            var loads = await _loadRepository.GetAllAsync();

            return [.. loads.Select(l => new GetLoadDto
            {
                LoadId = l.LoadId,
                LoadReference = l.LoadReference,
                LoadInfo = l.LoadInfo,
                LoadGroup = l.LoadGroup,
                CustomerId = l.CustomerId,
                ShipmentId = l.ShipmentId
            })];
        }

        public async Task<string> CreateLoadAsync(CreateLoadDto loadDto)
        {
            _ = await _customerService.GetCustomerByIdAsync(loadDto.CustomerId) ??
                throw new Exception("Customer not found");

            _ = await _shipmentService.GetShipmentByIdAsync(loadDto.ShipmentId) ??
                throw new Exception("Shipment not found");

            var load = new Load
            {
                LoadId = Guid.NewGuid().ToString(),
                LoadReference = loadDto.LoadReference,
                LoadInfo = loadDto.LoadInfo,
                LoadGroup = loadDto.LoadGroup,
                CustomerId = loadDto.CustomerId,
                ShipmentId = loadDto.ShipmentId
            };

            await _loadRepository.AddAsync(load);

            return load.LoadId;
        }

        public async Task UpdateLoadAsync(string loadId, UpdateLoadDto loadDto)
        {
            var load = await _loadRepository.GetByIdAsync(loadId) ??
                throw new Exception("Load not found");

            _ = await _customerService.GetCustomerByIdAsync(loadDto.CustomerId) ??
                throw new Exception("Customer not found");

            _ = await _shipmentService.GetShipmentByIdAsync(loadDto.ShipmentId) ??
                throw new Exception("Shipment not found");

            load.LoadReference = loadDto.LoadReference;
            load.LoadInfo = loadDto.LoadInfo;
            load.LoadGroup = loadDto.LoadGroup;
            load.CustomerId = loadDto.CustomerId;
            load.ShipmentId = loadDto.ShipmentId;

            await _loadRepository.UpdateAsync(load);
        }

        public async Task DeleteLoadAsync(string loadId)
        {
            await _loadRepository.DeleteAsync(loadId);
        }
    }
}