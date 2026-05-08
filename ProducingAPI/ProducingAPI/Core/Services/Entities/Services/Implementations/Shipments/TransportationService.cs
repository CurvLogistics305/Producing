using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Transportation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Shipments
{
    public class TransportationService(ITransportationRepository transportationRepository) : ITransportationService
    {
        private readonly ITransportationRepository _transportationRepository = transportationRepository;

        public async Task<int> CreateTransportationAsync(CreateTransportationDto dto)
        {
            ValidateCreate(dto);

            //if (dto.OrderId == null || dto.OrderId == 0)
            //    throw new Exception("OrderId must be provided when creating Transportation.");

            var entity = new Transportation
            {
                TransportCode = dto.TransportCode,
                CarrierId = dto.CarrierId,
                CarrierEmail = dto.CarrierEmail,

                FreightUOM = dto.FreightUOM!,
                FreightBilling = dto.FreightBilling!,
                FreightPrice = dto.FreightPrice,

                FreightCost = dto.FreightCost,
                VehicleNumber = dto.VehicleNumber,
                TrailerNumber = dto.TrailerNumber,
                InvoiceNumber = dto.InvoiceNumber,
                RecorderNumber = dto.RecorderNumber,
                Temperature = dto.Temperature,

                CarrierName = dto.CarrierName,
                FreightMethod = dto.FreightMethod,
                //OrderId = dto.OrderId.Value
                //NOTE: KQYR QA PO BOHET,
                //CreatedById = dto.CreatedById
                //Suspect to be removed:
                AccountingHold = dto.AccountingHold.Value,
                HideCarrier = dto.HideCarrier.Value,
            };

            await _transportationRepository.AddAsync(entity);
            return entity.TransportationId;
        }

        public async Task<List<GetTransportationDto>> GetAllTransportationsAsync()
        {
            var list = await _transportationRepository.GetAllAsync();

            return [.. list.Select(t => new GetTransportationDto
            {
                TransportationId = t.TransportationId,
                TransportCode = t.TransportCode,
                CarrierId = t.CarrierId,
                CarrierEmail = t.CarrierEmail,
                FreightUOM = t.FreightUOM,
                FreightCost = t.FreightCost ?? 0,
                FreightPrice = t.FreightPrice ?? 0,
                FreightBilling = t.FreightBilling,
                VehicleNumber = t.VehicleNumber,
                TrailerNumber = t.TrailerNumber,
                InvoiceNumber = t.InvoiceNumber,
                AccountingHold = t.AccountingHold,
                HideCarrier = t.HideCarrier,
                CarrierName = t.CarrierName,
                FreightMethod = t.FreightMethod,
                RecorderNumber = t.RecorderNumber,
                Temperature = t.Temperature,
                //OrderId = t.OrderId,

                CreatedById = t.CreatedById,
                UpdatedById = t.UpdatedById,
                CreatedDate = t.CreatedDate,
                LastUpdatedOn = t.LastUpdatedOn
            })];
        }

        public async Task<GetTransportationDto> GetTransportationByIdAsync(int transportationId)
        {
            var t = await _transportationRepository.GetByIdAsync(transportationId)
                ?? throw new Exception("Transportation not found");

            return new GetTransportationDto
            {
                TransportationId = t.TransportationId,
                TransportCode = t.TransportCode,
                CarrierId = t.CarrierId,
                CarrierEmail = t.CarrierEmail,
                FreightUOM = t.FreightUOM,
                FreightCost = t.FreightCost ?? 0,
                FreightPrice = t.FreightPrice ?? 0,
                FreightBilling = t.FreightBilling,
                VehicleNumber = t.VehicleNumber,
                TrailerNumber = t.TrailerNumber,
                InvoiceNumber = t.InvoiceNumber,
                AccountingHold = t.AccountingHold,
                HideCarrier = t.HideCarrier,
                CarrierName = t.CarrierName,
                FreightMethod = t.FreightMethod,
                RecorderNumber = t.RecorderNumber,
                Temperature = t.Temperature,
                //OrderId = t.OrderId,

                CreatedById = t.CreatedById,
                UpdatedById = t.UpdatedById,
                CreatedDate = t.CreatedDate,
                LastUpdatedOn = t.LastUpdatedOn
            };
        }

        public async Task UpdateTransportationAsync(int transportationId, UpdateTransportationDto dto)
        {
            ValidateUpdate(dto);

            var t = await _transportationRepository.GetByIdAsync(transportationId)
                ?? throw new Exception("Transportation not found");

            // Nullable updates
            if (!string.IsNullOrWhiteSpace(dto.TransportCode))
                t.TransportCode = dto.TransportCode;

            //if (dto.CarrierId.HasValue)
            //    t.CarrierId = dto.CarrierId.Value;
            t.CarrierId = dto.CarrierId;

            if (!string.IsNullOrWhiteSpace(dto.CarrierEmail))
                t.CarrierEmail = dto.CarrierEmail;

            if (!string.IsNullOrWhiteSpace(dto.FreightUOM))
                t.FreightUOM = dto.FreightUOM;

            //if (dto.FreightCost.HasValue)
            //    t.FreightCost = dto.FreightCost;
            t.FreightCost = dto.FreightCost;

            //if (dto.FreightPrice.HasValue)
            //    t.FreightPrice = dto.FreightPrice;
            t.FreightPrice = dto.FreightPrice;

            if (!string.IsNullOrWhiteSpace(dto.FreightBilling))
                t.FreightBilling = dto.FreightBilling;

            if (!string.IsNullOrWhiteSpace(dto.VehicleNumber))
                t.VehicleNumber = dto.VehicleNumber;

            if (!string.IsNullOrWhiteSpace(dto.TrailerNumber))
                t.TrailerNumber = dto.TrailerNumber;

            if (!string.IsNullOrWhiteSpace(dto.InvoiceNumber))
                t.InvoiceNumber = dto.InvoiceNumber;

            if (dto.AccountingHold.HasValue)
                t.AccountingHold = dto.AccountingHold.Value;

            if (dto.HideCarrier.HasValue)
                t.HideCarrier = dto.HideCarrier.Value;

            if (!string.IsNullOrWhiteSpace(dto.CarrierName))
                t.CarrierName = dto.CarrierName;

            if (!string.IsNullOrWhiteSpace(dto.FreightMethod))
                t.FreightMethod = dto.FreightMethod;

            if (!string.IsNullOrWhiteSpace(dto.RecorderNumber))
                t.RecorderNumber = dto.RecorderNumber;

            t.Temperature = dto.Temperature;

            t.UpdatedById = dto.UpdatedById;

            await _transportationRepository.UpdateAsync(t);
        }

        private static void ValidateCreate(CreateTransportationDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FreightUOM))
                throw new Exception("Freight UOM is required.");

            if (string.IsNullOrWhiteSpace(dto.FreightBilling))
                throw new Exception("Freight Billing is required.");

            if (dto.FreightCost < 0)
                throw new Exception("Freight Cost cannot be negative.");

            if (dto.FreightPrice < 0)
                throw new Exception("Freight Price cannot be negative.");

            if (dto.Temperature?.Length > 100)
                throw new Exception("Temperature must be 100 characters or fewer.");
        }

        private static void ValidateUpdate(UpdateTransportationDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FreightUOM))
                throw new Exception("Freight UOM is required.");

            if (string.IsNullOrWhiteSpace(dto.FreightBilling))
                throw new Exception("Freight Billing is required.");

            if (dto.FreightCost < 0)
                throw new Exception("Freight Cost cannot be negative.");

            if (dto.FreightPrice < 0)
                throw new Exception("Freight Price cannot be negative.");

            if (dto.Temperature?.Length > 100)
                throw new Exception("Temperature must be 100 characters or fewer.");
        }

        public async Task DeleteTransportationAsync(int transportationId)
        {
            _ = await _transportationRepository.GetByIdAsync(transportationId)
                ?? throw new Exception("Transportation not found");

            await _transportationRepository.DeleteAsync(transportationId);
        }
    }
}
