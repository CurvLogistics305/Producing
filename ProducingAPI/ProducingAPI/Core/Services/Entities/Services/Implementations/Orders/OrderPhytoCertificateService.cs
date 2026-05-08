using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderPhytoCertificate;
using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Orders
{
    public class OrderPhytoCertificateService(IOrderPhytoCertificateRepository repository) : IOrderPhytoCertificateService
    {
        private readonly IOrderPhytoCertificateRepository _repository = repository;

        public async Task<GetOrderPhytoCertificateDto?> GetByOrderIdAsync(int orderId)
        {
            var cert = await _repository.GetByOrderIdAsync(orderId);
            if (cert == null) return null;

            return MapToDto(cert);
        }

        public async Task<int> CreateAsync(CreateOrderPhytoCertificateDto dto)
        {
            var entity = new OrderPhytoCertificate
            {
                OrderId = dto.OrderId,
                CreatedById = dto.UpdatedById,
                UpdatedById = dto.UpdatedById,

                InspectionDate = dto.InspectionDate,
                InspectionTime = dto.InspectionTime,
                TransportMethod = dto.TransportMethod,
                LoadingPort = dto.LoadingPort,
                CountryOfDest = dto.CountryOfDest,
                PortOfEntry = dto.PortOfEntry,
                InspectionCo = dto.InspectionCo,
                CommentsAndCustomDescription = dto.CommentsAndCustomDescription,

                Origin = dto.Origin,
                Fda = dto.Fda,
                ExportCarrier = dto.ExportCarrier,
                FlightNumber = dto.FlightNumber,
                IrsNumber = dto.IrsNumber,
                PortOfEntryCustoms = dto.PortOfEntryCustoms,
                Customs = dto.Customs
            };

            await _repository.AddAsync(entity);

            return entity.OrderPhytoCertificateId;
        }

        public async Task UpdateAsync(int certificateId, UpdateOrderPhytoCertificateDto dto)
        {
            var entity = await _repository.GetByIdAsync(certificateId)
                ?? throw new Exception("Phyto certificate not found");

            entity.UpdatedById = dto.UpdatedById;

            entity.InspectionDate = dto.InspectionDate;
            entity.InspectionTime = dto.InspectionTime;
            entity.TransportMethod = dto.TransportMethod;
            entity.LoadingPort = dto.LoadingPort;
            entity.CountryOfDest = dto.CountryOfDest;
            entity.PortOfEntry = dto.PortOfEntry;
            entity.InspectionCo = dto.InspectionCo;
            entity.CommentsAndCustomDescription = dto.CommentsAndCustomDescription;

            entity.Origin = dto.Origin;
            entity.Fda = dto.Fda;
            entity.ExportCarrier = dto.ExportCarrier;
            entity.FlightNumber = dto.FlightNumber;
            entity.IrsNumber = dto.IrsNumber;
            entity.PortOfEntryCustoms = dto.PortOfEntryCustoms;
            entity.Customs = dto.Customs;

            await _repository.UpdateAsync(entity);
        }

        private static GetOrderPhytoCertificateDto MapToDto(OrderPhytoCertificate cert) => new()
        {
            OrderPhytoCertificateId = cert.OrderPhytoCertificateId,
            OrderId = cert.OrderId,

            InspectionDate = cert.InspectionDate,
            InspectionTime = cert.InspectionTime,
            TransportMethod = cert.TransportMethod,
            LoadingPort = cert.LoadingPort,
            CountryOfDest = cert.CountryOfDest,
            PortOfEntry = cert.PortOfEntry,
            InspectionCo = cert.InspectionCo,
            CommentsAndCustomDescription = cert.CommentsAndCustomDescription,

            Origin = cert.Origin,
            Fda = cert.Fda,
            ExportCarrier = cert.ExportCarrier,
            FlightNumber = cert.FlightNumber,
            IrsNumber = cert.IrsNumber,
            PortOfEntryCustoms = cert.PortOfEntryCustoms,
            Customs = cert.Customs,

            CreatedDate = cert.CreatedDate,
            LastUpdatedOn = cert.LastUpdatedOn,
            CreatedById = cert.CreatedById,
            UpdatedById = cert.UpdatedById
        };
    }
}
