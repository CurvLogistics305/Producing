using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Drivers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Drivers;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Drivers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Drivers;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Drivers
{
    public class DriverService : IDriverService
    {
        private readonly IDriverRepository _driverRepository;
        private readonly IContactInfoService _contactInfoService;
        private readonly IInvitationService _invitationService;

        public DriverService(IDriverRepository driverRepository,
            IContactInfoService contactInfoService,
            IInvitationService invitationService)
        {
            _driverRepository = driverRepository;
            _contactInfoService = contactInfoService;
            _invitationService = invitationService;
        }

        public async Task<GetDriverDto> GetDriverByIdAsync(int driverId)
        {
            var driver = await _driverRepository.GetByIdAsync(driverId);
            return driver == null
                ? throw new Exception("Driver not found")
                : new GetDriverDto
                {
                    DriverId = driver.DriverId,
                    ContactInfoId = driver.ContactInfoId,
                    //ContactInfo = new GetContactInfoDto
                    //{
                    //    ContactInfoId = driver.ContactInfo.ContactInfoId,
                    //    Email = driver.ContactInfo.Email,
                    //    Phone = driver.ContactInfo.Phone
                    //},
                    SendInvite = driver.SendInvite,
                    TrackingMethod = driver.TrackingMethod,
                    SegmentId = driver.SegmentId,
                    DriverAssignmentStatus = driver.DriverAssignmentStatus,
                    DriverAssignmentId = driver.DriverAssignmentId,
                    InvitationId = driver.InvitationId
                    //Invitation = new GetInvitationDto
                    //{
                    //    InvitationId = driver.Invitation.InvitationId,
                    //    Status = driver.Invitation.Status,
                    //    SentAt = driver.Invitation.SentAt
                    //}
                };
        }

        public async Task<List<GetDriverDto>> GetAllDriversAsync()
        {
            var drivers = await _driverRepository.GetAllAsync();

            return drivers.Select(d => new GetDriverDto
            {
                DriverId = d.DriverId,
                ContactInfoId = d.ContactInfoId,
                //ContactInfo = new GetContactInfoDto
                //{
                //    ContactInfoId = d.ContactInfo.ContactInfoId,
                //    Email = d.ContactInfo.Email,
                //    Phone = d.ContactInfo.Phone
                //},
                SendInvite = d.SendInvite,
                TrackingMethod = d.TrackingMethod,
                SegmentId = d.SegmentId,
                DriverAssignmentStatus = d.DriverAssignmentStatus,
                DriverAssignmentId = d.DriverAssignmentId,
                InvitationId = d.InvitationId
                //Invitation = new GetInvitationDto
                //{
                //    InvitationId = d.Invitation.InvitationId,
                //    Status = d.Invitation.Status,
                //    SentAt = d.Invitation.SentAt
                //}
            }).ToList();
        }

        public async Task CreateDriverAsync(CreateDriverDto driverDto)
        {
            _ = await _contactInfoService.GetContactInfoByIdAsync(driverDto.ContactInfoId) ??
                throw new Exception("ContactInfo not found");

            _ = await _invitationService.GetInvitationByIdAsync(driverDto.InvitationId) ??
                throw new Exception("Invitation not found");

            var driver = new Driver
            {
                ContactInfoId = driverDto.ContactInfoId,
                SendInvite = driverDto.SendInvite,
                TrackingMethod = driverDto.TrackingMethod,
                SegmentId = driverDto.SegmentId,
                DriverAssignmentStatus = driverDto.DriverAssignmentStatus,
                DriverAssignmentId = driverDto.DriverAssignmentId,
                InvitationId = driverDto.InvitationId
            };

            await _driverRepository.AddAsync(driver);
        }

        public async Task UpdateDriverAsync(int driverId, UpdateDriverDto driverDto)
        {
            var driver = await _driverRepository.GetByIdAsync(driverId) ??
                throw new Exception("Driver not found");

            _ = await _contactInfoService.GetContactInfoByIdAsync(driverDto.ContactInfoId) ??
                throw new Exception("ContactInfo not found");

            _ = await _invitationService.GetInvitationByIdAsync(driverDto.InvitationId) ??
                throw new Exception("Invitation not found");

            driver.ContactInfoId = driverDto.ContactInfoId;
            driver.SendInvite = driverDto.SendInvite;
            driver.TrackingMethod = driverDto.TrackingMethod;
            driver.SegmentId = driverDto.SegmentId;
            driver.DriverAssignmentStatus = driverDto.DriverAssignmentStatus;
            driver.DriverAssignmentId = driverDto.DriverAssignmentId;
            driver.InvitationId = driverDto.InvitationId;

            await _driverRepository.UpdateAsync(driver);
        }

        public async Task DeleteDriverAsync(int driverId)
        {
            await _driverRepository.DeleteAsync(driverId);
        }
    }
}
