using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierContact;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Carriers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Carriers;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Carrier
{
    public class CarrierContactService(
        ICarrierContactRepository carrierContactRepository,
        IContactInfoService contactInfoService) : ICarrierContactService
    {
        private readonly ICarrierContactRepository _carrierContactRepository = carrierContactRepository;
        private readonly IContactInfoService _contactInfoService = contactInfoService;

        public async Task<List<GetCarrierContactDto>> GetCarrierContactsByCarrierIdAsync(int carrierId)
        {
            var contacts = await _carrierContactRepository.GetByCarrierIdAsync(carrierId);

            return [.. contacts.Select(cc => new GetCarrierContactDto
            {
                CarrierContactId = cc.CarrierContactId,
                CarrierId = cc.CarrierId,
                Name = cc.Name,
                ContactInfoId = cc.ContactInfoId,

                ContactInfo = new GetContactInfoDto
                {
                    ContactInfoId = cc.ContactInfo.ContactInfoId,
                    Name = cc.ContactInfo.Name,
                    Title = cc.ContactInfo.Title,
                    NickName = cc.ContactInfo.NickName,
                    DateOfBirth = cc.ContactInfo.DateOfBirth
                }

            })];
        }

        public async Task<GetCarrierContactDto> GetCarrierContactByIdAsync(int id)
        {
            var cc = await _carrierContactRepository.GetByIdAsync(id)
                ?? throw new Exception("CarrierContact not found");

            return new GetCarrierContactDto
            {
                CarrierContactId = cc.CarrierContactId,
                CarrierId = cc.CarrierId,
                Name = cc.Name,
                ContactInfoId = cc.ContactInfoId,

                ContactInfo = new GetContactInfoDto
                {
                    ContactInfoId = cc.ContactInfo.ContactInfoId,
                    Name = cc.ContactInfo.Name,
                    Title = cc.ContactInfo.Title,
                    NickName = cc.ContactInfo.NickName,
                    DateOfBirth = cc.ContactInfo.DateOfBirth
                }
            };
        }

        public async Task<int> CreateCarrierContactAsync(CreateCarrierContactDto dto)
        {
            // Validate ContactInfo exists
            _ = await _contactInfoService.GetContactInfoByIdAsync(dto.ContactInfoId)
                ?? throw new Exception("ContactInfo not found.");

            var carrierContact = new CarrierContact
            {
                Name = dto.Name,
                CarrierId = dto.CarrierId,
                ContactInfoId = dto.ContactInfoId
            };

            await _carrierContactRepository.AddAsync(carrierContact);

            return carrierContact.CarrierContactId;
        }

        public async Task UpdateCarrierContactAsync(int id, UpdateCarrierContactDto dto)
        {
            var cc = await _carrierContactRepository.GetByIdAsync(id)
                ?? throw new Exception("CarrierContact not found");

            // Validate
            _ = await _contactInfoService.GetContactInfoByIdAsync(dto.ContactInfoId)
                ?? throw new Exception("ContactInfo not found");

            cc.Name = dto.Name;
            cc.ContactInfoId = dto.ContactInfoId;

            await _carrierContactRepository.UpdateAsync(cc);
        }

        public async Task DeleteCarrierContactAsync(int id)
        {
            await _carrierContactRepository.DeleteAsync(id);
        }
    }
}
