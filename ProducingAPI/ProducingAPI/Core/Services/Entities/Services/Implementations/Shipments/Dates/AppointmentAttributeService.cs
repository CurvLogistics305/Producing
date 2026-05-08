using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.AppointmentAttribute;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Dates;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Dates
{
    public class AppointmentAttributeService(
        IAppointmentAttributeRepository appointmentAttributeRepository
        //,
        //ICarrierService carrierService,
        //IDirectionService directionService,
        //INoteService noteService,
        //IAppointmentServiceService appointmentServiceService,
        //IUserService userService,
        //IOrderService orderService
        ) : IAppointmentAttributeService
    {
        private readonly IAppointmentAttributeRepository _appointmentAttributeRepository = appointmentAttributeRepository;
        //NOTE: Ne Round 2 urgjent
        //private readonly ICarrierService _carrierService = carrierService;
        //private readonly IDirectionService _directionService = directionService;
        //private readonly INoteService _noteService = noteService;
        //private readonly IAppointmentServiceService _appointmentServiceService = appointmentServiceService;
        //private readonly IUserService _userService = userService;
        //private readonly IOrderService _orderService = orderService;

        public async Task<List<GetAppointmentAttributeDto>> GetAllAppointmentAttributesAsync()
        {
            var attributes = await _appointmentAttributeRepository.GetAllAsync();

            return [.. attributes.Select(attr => new GetAppointmentAttributeDto
            {
                AppointmentAttributeId = attr.AppointmentAttributeId,
                EquipmentId = attr.EquipmentId,
                CarrierId = attr.CarrierId,
                DirectionId = attr.DirectionId,
                TypeInfo = attr.TypeInfo,
                ServiceType = attr.ServiceType,
                TrailerType = attr.TrailerType
            })];
        }

        // Get AppointmentAttribute by ID
        public async Task<GetAppointmentAttributeDto> GetAppointmentAttributeByIdAsync(int appointmentAttributeId)
        {
            var appointmentAttribute = await _appointmentAttributeRepository.GetByIdAsync(appointmentAttributeId) ??
                throw new Exception("AppointmentAttribute not found");

            // Map related entities (e.g., Carrier, Direction, Notes, etc.)
            return new GetAppointmentAttributeDto
            {
                AppointmentAttributeId = appointmentAttribute.AppointmentAttributeId,
                EquipmentId = appointmentAttribute.EquipmentId,
                CarrierId = appointmentAttribute.CarrierId,
                DirectionId = appointmentAttribute.DirectionId,
                TypeInfo = appointmentAttribute.TypeInfo,
                ServiceType = appointmentAttribute.ServiceType,
                TrailerType = appointmentAttribute.TrailerType,
                //NoteIds = [.. appointmentAttribute.Notes.Select(n => n.NoteId)],
                //AppointmentServiceIds = appointmentAttribute.AppointmentServices.Select(a => a.AppointmentServiceId).ToList(),
                //NOTE: People = Users, mundet mos me kon funksionale, kqyre nRound 2
                //UserIds = [.. appointmentAttribute.People.Select(u => u.UserId)],
                //OrderIds = [.. appointmentAttribute.Orders.Select(o => o.OrderId)]
            };
        }

        // Create a new AppointmentAttribute
        public async Task<int> CreateAppointmentAttributeAsync(CreateAppointmentAttributeDto dto)
        {
            // Create entity and map properties
            var appointmentAttribute = new AppointmentAttribute
            {
                EquipmentId = dto.EquipmentId,
                CarrierId = dto.CarrierId,
                DirectionId = dto.DirectionId,
                TypeInfo = dto.TypeInfo,
                ServiceType = dto.ServiceType,
                TrailerType = dto.TrailerType,
                // Handle related entities as needed
            };

            // Persist to the repository
            await _appointmentAttributeRepository.AddAsync(appointmentAttribute);

            // Return the newly created ID
            return appointmentAttribute.AppointmentAttributeId;
        }

        // Update an existing AppointmentAttribute
        public async Task UpdateAppointmentAttributeAsync(int appointmentAttributeId, UpdateAppointmentAttributeDto dto)
        {
            var appointmentAttribute = await _appointmentAttributeRepository.GetByIdAsync(appointmentAttributeId) ??
                throw new Exception("AppointmentAttribute not found");

            // Update properties
            appointmentAttribute.EquipmentId = dto.EquipmentId;
            appointmentAttribute.CarrierId = dto.CarrierId;
            appointmentAttribute.DirectionId = dto.DirectionId;
            appointmentAttribute.TypeInfo = dto.TypeInfo;
            appointmentAttribute.ServiceType = dto.ServiceType;
            appointmentAttribute.TrailerType = dto.TrailerType;

            // Update related entities as needed (Notes, Appointment Services, Users, Orders)
            // This can involve fetching related entities and associating them with the AppointmentAttribute

            // Persist the updates
            await _appointmentAttributeRepository.UpdateAsync(appointmentAttribute);
        }

        // Delete an AppointmentAttribute by ID
        public async Task DeleteAppointmentAttributeAsync(int appointmentAttributeId)
        {
            _ = await _appointmentAttributeRepository.GetByIdAsync(appointmentAttributeId) ??
                throw new Exception("AppointmentAttribute not found");

            await _appointmentAttributeRepository.DeleteAsync(appointmentAttributeId);
        }
    }
}
