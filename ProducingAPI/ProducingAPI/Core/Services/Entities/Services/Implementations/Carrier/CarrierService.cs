using ProducingAPI.Core.Domain.DTOs.Entities.Carrier;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Phone;
using ProducingAPI.Core.Domain.DTOs.GlobalSearch;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Insurances;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Entities.Interfaces.Accounts;
using ProducingAPI.Core.Services.Entities.Interfaces.Insurances;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Carriers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Validators;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Carriers;
using ProducingAPI.Core.Services.Entities.Interfaces.Carriers;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Carrier
{
    public class CarrierService(
            ICarrierRepository carrierRepository,
            IContactInfoService contactInfoService,
            ICarrierContactService carrierContactService,
            IAddressService addressService,
            IEmailService emailService,
            IPhoneService phoneService,
            IBusinessClaimService businessClaimService,
            IAccountService accountService,
            IAccountDetailService accountDetailService,
            IAuthorityService authorityService
            ) : ICarrierService
    {
        private readonly ICarrierRepository _carrierRepository = carrierRepository;
        private readonly IContactInfoService _contactInfoService = contactInfoService;
        private readonly ICarrierContactService _carrierContactService = carrierContactService;
        private readonly IAddressService _addressService = addressService;
        private readonly IEmailService _emailService = emailService;
        private readonly IPhoneService _phoneService = phoneService;
        private readonly IBusinessClaimService _businessClaimService = businessClaimService;
        private readonly IAccountService _accountService = accountService;
        private readonly IAccountDetailService _accountDetailService = accountDetailService;
        private readonly IAuthorityService _authorityService = authorityService;

        public async Task<List<SearchItemDto>> SearchAsync(string query)
        {
            var carriers = await _carrierRepository.SearchAsync(query, 10);

            return [.. carriers.Select(c => new SearchItemDto
            {
                Id = c.CarrierId,

                // Main identifier
                Label = c.Name,

                // Context info (very important UX decision)
                SubLabel =
                    !string.IsNullOrEmpty(c.McNumber) ? $"MC: {c.McNumber}" :
                    !string.IsNullOrEmpty(c.DotNumber) ? $"DOT: {c.DotNumber}" :
                    !string.IsNullOrEmpty(c.FederalEIN) ? $"EIN: {c.FederalEIN}" :
                    c.VatNumber,

                Type = "Carrier",

                Route = $"/carriers/view/{c.CarrierId}"
            })];
        }

        public async Task<PaginatedResult<GetCarrierDto>> GetCarriersPaginatedAsync(CarrierQueryParameters parameters)
        {
            return await _carrierRepository.GetCarriersPaginatedAsync(parameters);
        }

        public async Task<List<GetCarrierDto>> GetAllCarriersAsync()
        {
            var carriers = await _carrierRepository.GetAllAsync();
            var result = new List<GetCarrierDto>();

            foreach (var carrier in carriers)
            {
                var contacts = await _carrierContactService
                    .GetCarrierContactsByCarrierIdAsync(carrier.CarrierId);

                result.Add(new GetCarrierDto
                {
                    CarrierId = carrier.CarrierId,
                    Name = carrier.Name,
                    CarrierStatusId = carrier.CarrierStatusId,
                    FederalEIN = carrier.FederalEIN,
                    Arb = carrier.Arb,
                    Type = carrier.Type,
                    McNumber = carrier.McNumber,
                    DotNumber = carrier.DotNumber,
                    VatNumber = carrier.VatNumber,

                    ClaimId = carrier.ClaimId,
                    BillingId = carrier.BillingId,
                    ParentAccountId = carrier.ParentAccountId,
                    AuthorityId = carrier.AuthorityId,

                    ImageUrl = carrier.ImageUrl,
                    CreatedById = carrier.CreatedById,
                    CreatedDate = carrier.CreatedDate,
                    UpdatedById = carrier.UpdatedById,
                    LastUpdatedOn = carrier.LastUpdatedOn,

                    // NEW MULTI-CONTACT SUPPORT
                    ContactInfoIds = [.. contacts
                        .Select(c => c.ContactInfoId)
                        .Distinct()],

                    CarrierContacts = contacts,

                    ScacIds = carrier.Scac?.Select(s => s.ScacId).ToList() ?? [],
                    EquipmentIds = carrier.Equipments?.Select(eq => eq.EquipmentId).ToList() ?? [],
                    InsuranceIds = carrier.Insurances?.Select(i => i.InsuranceId).ToList() ?? [],
                    ModeIds = carrier.Modes?.Select(m => m.ModeId).ToList() ?? [],
                    CarrierServiceIds = carrier.CarrierServices?.Select(cs => cs.ServiceId).ToList() ?? [],
                    AllowedCurrencyIds = carrier.AllowedCurrencies?.Select(ac => ac.AllowedCurrencyId).ToList() ?? [],
                    OfferContactIds = carrier.OfferContacts?.Select(oc => oc.OfferContactId).ToList() ?? []
                });
            }

            return result;
        }

        public async Task<GetCarrierDto> GetCarrierByIdAsync(int carrierId)
        {
            //var carrier = await _carrierRepository.GetByIdAsync(carrierId)
            //    ?? throw new Exception("Carrier not found");

            return await _carrierRepository.GetCarrierDetailsAsync(carrierId) ?? throw new Exception("Carrier not found");
            //var carrierContacts = await _carrierContactService
            //    .GetCarrierContactsByCarrierIdAsync(carrierId);

            //var addresses = await _addressService.GetAddressesByCarrierIdAsync(carrierId);
            //var emails = await _emailService.GetEmailsByCarrierIdAsync(carrierId);
            //var phones = await _phoneService.GetPhonesByCarrierIdAsync(carrierId);

            //return new GetCarrierDto
            //{
            //    CarrierId = carrier.CarrierId,
            //    Name = carrier.Name,
            //    CarrierStatusId = carrier.CarrierStatusId,
            //    FederalEIN = carrier.FederalEIN,
            //    Arb = carrier.Arb,
            //    Type = carrier.Type,
            //    McNumber = carrier.McNumber,
            //    DotNumber = carrier.DotNumber,
            //    VatNumber = carrier.VatNumber,

            //    ClaimId = carrier.ClaimId,
            //    BillingId = carrier.BillingId,
            //    ParentAccountId = carrier.ParentAccountId,
            //    AuthorityId = carrier.AuthorityId,

            //    ImageUrl = carrier.ImageUrl,
            //    CreatedById = carrier.CreatedById,
            //    CreatedDate = carrier.CreatedDate,
            //    UpdatedById = carrier.UpdatedById,
            //    LastUpdatedOn = carrier.LastUpdatedOn,

            //    // Multi-contact improvement
            //    ContactInfoIds = [.. carrierContacts
            //        .Select(c => c.ContactInfoId)
            //        .Distinct()],

            //    CarrierContacts = carrierContacts,

            //    // NEW OWNED ENTITIES
            //    AddressIds = [.. addresses.Select(a => a.AddressId)],
            //    EmailIds = [.. emails.Select(e => e.EmailId)],
            //    PhoneIds = [.. phones.Select(p => p.PhoneId)],

            //    Addresses = addresses,
            //    Emails = emails,
            //    Phones = phones,
            //    //ScacIds = carrier.Scac.Select(s => s.ScacId).ToList(),
            //    //EquipmentIds = carrier.Equipments.Select(eq => eq.EquipmentId).ToList(),
            //    //InsuranceIds = carrier.Insurances.Select(i => i.InsuranceId).ToList(),
            //    //ModeIds = carrier.Modes.Select(m => m.ModeId).ToList(),
            //    //CarrierServiceIds = carrier.CarrierServices.Select(cs => cs.ServiceId).ToList(),
            //    //AllowedCurrencyIds = carrier.AllowedCurrencies.Select(ac => ac.AllowedCurrencyId).ToList(),
            //    //OfferContactIds = carrier.OfferContacts.Select(oc => oc.OfferContactId).ToList()
            //};
        }

        public async Task UpdateCarrierAsync(int carrierId, UpdateCarrierDto carrierDto)
        {
            var carrier = await _carrierRepository.GetByIdAsync(carrierId) ??
                throw new Exception("Carrier not found");

            // Update related entities
            //await _billingService.UpdateBillingAsync(carrier.BillingId, carrierDto.Billing);
            //await _businessClaimService.UpdateBusinessClaimAsync(carrier.ClaimId, carrierDto.Claim);
            //await _customerContactService.UpdateCustomerContactAsync(carrier.CustomerContactId, carrierDto.Contact);
            //await _contactOwnerService.UpdateContactOwnerAsync(carrier.ContactOwnerId, carrierDto.ContactOwner);

            //// Update Addresses, Emails, Phones
            //await _addressService.UpdateAddressesAsync(carrierDto.AddressIds);
            //await _emailService.UpdateEmailsAsync(carrierDto.EmailIds);
            //await _phoneService.UpdatePhonesAsync(carrierDto.PhoneIds);

            // Update carrier's own properties
            carrier.Name = carrierDto.Name;
            carrier.CarrierStatusId = carrierDto.CarrierStatusId;
            carrier.FederalEIN = carrierDto.FederalEIN;
            carrier.Arb = carrierDto.Arb;
            carrier.Type = carrierDto.Type;
            carrier.McNumber = carrierDto.McNumber;
            carrier.DotNumber = carrierDto.DotNumber;
            carrier.VatNumber = carrierDto.VatNumber;
            carrier.ImageUrl = carrierDto.ImageUrl;
            carrier.UpdatedById = carrierDto.UpdatedById;

            if (carrierDto.Claim != null)
            {
                if (carrierDto.Claim.ClaimId.HasValue && carrierDto.Claim.ClaimId.Value > 0)
                {
                    carrier.ClaimId = carrierDto.Claim.ClaimId.Value;
                }
                else if (!string.IsNullOrWhiteSpace(carrierDto.Claim.ClaimName))
                {
                    var carrierContacts = await _carrierContactService.GetCarrierContactsByCarrierIdAsync(carrierId);
                    var contactInfoId = carrierDto.Claim.ContactInfoId > 0
                        ? carrierDto.Claim.ContactInfoId
                        : carrierContacts.Select(x => x.ContactInfoId).FirstOrDefault();

                    if (contactInfoId <= 0)
                        throw new Exception("A contact info is required to create a business claim.");

                    var claimId = await _businessClaimService.CreateBusinessClaimAsync(new Core.Domain.DTOs.Entities.Insurances.BusinessClaims.CreateBusinessClaimDto
                    {
                        ClaimName = carrierDto.Claim.ClaimName,
                        Description = carrierDto.Claim.Description,
                        FaxNumber = carrierDto.Claim.FaxNumber,
                        ContactInfoId = contactInfoId
                    });

                    carrier.ClaimId = claimId;
                }
            }
            else if (carrierDto.ClaimId > 0)
            {
                carrier.ClaimId = carrierDto.ClaimId;
            }

            if (carrierDto.ParentAccount != null)
            {
                if (carrierDto.ParentAccount.AccountId.HasValue && carrierDto.ParentAccount.AccountId.Value > 0)
                {
                    carrier.ParentAccountId = carrierDto.ParentAccount.AccountId.Value;
                }
                else if (!string.IsNullOrWhiteSpace(carrierDto.ParentAccount.Name))
                {
                    int? accountDetailId = carrierDto.ParentAccount.AccountDetailId;
                    if (carrierDto.ParentAccount.AccountDetail != null)
                    {
                        accountDetailId = await _accountDetailService.CreateAccountDetailAsync(
                            carrierDto.ParentAccount.AccountDetail
                        );
                    }

                    var accountId = await _accountService.CreateAccountAsync(new Core.Domain.DTOs.Entities.Accounts.CreateAccountDto
                    {
                        Name = carrierDto.ParentAccount.Name,
                        Type = carrierDto.ParentAccount.Type,
                        AccountDetailId = accountDetailId
                    });

                    carrier.ParentAccountId = accountId;
                }
            }
            else
            {
                carrier.ParentAccountId = carrierDto.ParentAccountId;
            }

            if (carrierDto.Authority != null)
            {
                if (carrierDto.Authority.AuthorityId.HasValue && carrierDto.Authority.AuthorityId.Value > 0)
                {
                    carrier.AuthorityId = carrierDto.Authority.AuthorityId.Value;
                }
                else if (!string.IsNullOrWhiteSpace(carrierDto.Authority.CommonAuthority) ||
                         !string.IsNullOrWhiteSpace(carrierDto.Authority.ContractAuthority))
                {
                    var authorityId = await _authorityService.CreateAuthorityAsync(new Core.Domain.DTOs.Entities.Carrier.Authority.CreateAuthorityDto
                    {
                        CommonAuthority = carrierDto.Authority.CommonAuthority,
                        ContractAuthority = carrierDto.Authority.ContractAuthority
                    });

                    carrier.AuthorityId = authorityId;
                }
            }
            else
            {
                carrier.AuthorityId = carrierDto.AuthorityId;
            }
            // Update collections by delegating to related services
            //await _addressService.UpdateAddressesForCarrierAsync(carrierId, carrierDto.AddressIds);
            //await _emailService.UpdateEmailsForCarrierAsync(carrierId, carrierDto.EmailIds);
            //await _phoneService.UpdatePhonesForCarrierAsync(carrierId, carrierDto.PhoneIds);
            //await _scacService.UpdateScacsForCarrierAsync(carrierId, carrierDto.ScacIds);
            //await _equipmentService.UpdateEquipmentsForCarrierAsync(carrierId, carrierDto.EquipmentIds);
            //await _insuranceService.UpdateInsurancesForCarrierAsync(carrierId, carrierDto.InsuranceIds);
            //await _modeService.UpdateModesForCarrierAsync(carrierId, carrierDto.ModeIds);
            //await _carrierServiceService.UpdateCarrierServicesForCarrierAsync(carrierId, carrierDto.CarrierServiceIds);
            //await _allowedCurrencyService.UpdateAllowedCurrenciesForCarrierAsync(carrierId, carrierDto.AllowedCurrencyIds);
            //await _offerContactService.UpdateOfferContactsForCarrierAsync(carrierId, carrierDto.OfferContactIds);

            if (carrierDto.ContactInfoIds != null)
                foreach (var contactInfoId in carrierDto.ContactInfoIds.Distinct())
                    _ = await _contactInfoService.GetContactInfoByIdAsync(contactInfoId)
                        ?? throw new Exception($"ContactInfo {contactInfoId} not found.");

            if (carrierDto.AddressIds != null)
                foreach (var addressId in carrierDto.AddressIds.Distinct())
                    await _addressService.ValidateOwnershipAsync(addressId, OwnerType.Carrier, carrierId);

            if (carrierDto.EmailIds != null)
                foreach (var emailId in carrierDto.EmailIds.Distinct())
                    await _emailService.ValidateOwnershipAsync(emailId, OwnerType.Carrier, carrierId);

            if (carrierDto.PhoneIds != null)
                foreach (var phoneId in carrierDto.PhoneIds.Distinct())
                    await _phoneService.ValidateOwnershipAsync(phoneId, OwnerType.Carrier, carrierId);

            await _carrierRepository.UpdateCarrierWithRelationsAsync(
                carrier,
                carrierDto.ContactInfoIds,
                carrierDto.AddressIds,
                carrierDto.EmailIds,
                carrierDto.PhoneIds
            );
        }

        public async Task DeleteCarrierAsync(int carrierId)
        {
            _ = await _carrierRepository.GetByIdAsync(carrierId) ??
                throw new Exception("Carrier not found");

            await _carrierRepository.DeleteAsync(carrierId);
        }

        public async Task<int> CreateCompleteCarrierAsync(CreateCompleteCarrierDto dto)
        {
            if (dto.ContactInfoIds == null || dto.ContactInfoIds.Count == 0)
                throw new Exception("At least one ContactInfo is required.");

            // Validate ContactInfos exist
            foreach (var id in dto.ContactInfoIds.Distinct())
                _ = await _contactInfoService.GetContactInfoByIdAsync(id)
                    ?? throw new Exception($"ContactInfo {id} not found");

            // Create Claim (existing vs new)
            BusinessClaim claim = null;

            if (dto.Claim != null)
            {
                claim = new BusinessClaim
                {
                    ClaimId = dto.Claim.ClaimId ?? 0,
                    ClaimName = dto.Claim.ClaimName,
                    Description = dto.Claim.Description,
                    FaxNumber = dto.Claim.FaxNumber,
                    ContactInfoId = dto.Claim.ContactInfoId
                };
            }

            // Create Parent Account (existing or new)
            Account parentAccount = null;
            if (dto.ParentAccount != null)
            {
                if (dto.ParentAccount.AccountId > 0)
                {
                    parentAccount = new Account { AccountId = dto.ParentAccount.AccountId.Value };
                }
                else
                {
                    var detail = dto.ParentAccount.AccountDetail == null
                        ? null
                        : new AccountDetail
                        {
                            Type = dto.ParentAccount.AccountDetail.Type,
                            Name = dto.ParentAccount.AccountDetail.Name,
                            McNumber = dto.ParentAccount.AccountDetail.McNumber,
                            DotNumber = dto.ParentAccount.AccountDetail.DotNumber,
                            IsShareable = dto.ParentAccount.AccountDetail.IsShareable
                        };

                    parentAccount = new Account
                    {
                        Name = dto.ParentAccount.Name,
                        Type = dto.ParentAccount.Type,
                        AccountDetail = detail
                    };
                }
            }

            // Create Authority
            Authority authority = null;
            if (dto.Authority != null)
            {
                authority = dto.Authority.AuthorityId > 0
                    ? new Authority { AuthorityId = dto.Authority.AuthorityId.Value }
                    : new Authority
                    {
                        CommonAuthority = dto.Authority.CommonAuthority,
                        ContractAuthority = dto.Authority.ContractAuthority
                    };
            }

            // Create carrier
            var carrier = new ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers.Carrier
            {
                Name = dto.Name,
                CarrierStatusId = dto.CarrierStatusId,
                FederalEIN = dto.FederalEIN,
                Arb = dto.Arb,
                Type = dto.Type,
                McNumber = dto.McNumber,
                DotNumber = dto.DotNumber,
                VatNumber = dto.VatNumber,
                ImageUrl = dto.ImageUrl,
                CreatedById = dto.CreatedById
            };

            // Transaction handled inside repository
            var carrierId = await _carrierRepository.AddCarrierWithRelatedEntitiesAsync(
                carrier,
                dto.ContactInfoIds,
                claim,
                parentAccount,
                authority
            );

            //
            // 7. CREATE NEW ADDRESSES (addressId = 0)
            //
            foreach (var newAddress in dto.Addresses.Where(a => a.AddressId == 0))
            {
                var createDto = new CreateAddressDto
                {
                    Line1 = newAddress.Line1,
                    Line2 = newAddress.Line2,
                    City = newAddress.City,
                    State = newAddress.State,
                    Zip = newAddress.Zip,
                    Lon = newAddress.Lon,
                    Lat = newAddress.Lat,
                    Type = newAddress.Type,
                    IsPrimary = newAddress.IsPrimary,
                    CountryId = newAddress.CountryId,

                    ContactInfoId = null,
                    CustomerId = null,
                    CarrierId = carrierId
                };

                await _addressService.CreateAddressAsync(createDto);
            }

            //
            // 8. ASSIGN EXISTING ADDRESSES (addressId > 0)
            //
            foreach (var addressId in dto.AddressIds)
            {
                var address = await _addressService.GetAddressByIdAsync(addressId);

                if (address.ContactInfoId != null)
                    throw new Exception("Address belongs to ContactInfo, not Carrier.");

                await _addressService.AssignToCarrierAsync(addressId, carrierId);
            }

            //
            // 9. CREATE NEW EMAILS (emailId = 0)
            //
            foreach (var newEmail in dto.Emails.Where(e => e.EmailId == 0))
            {
                var createDto = new CreateEmailDto
                {
                    EmailAddress = newEmail.EmailAddress,
                    Type = newEmail.Type,
                    IsPrimary = newEmail.IsPrimary,

                    ContactInfoId = null,
                    CustomerId = null,
                    CarrierId = carrierId
                };

                await _emailService.CreateEmailAsync(createDto);
            }

            //
            // 10. ASSIGN EXISTING EMAILS (emailId > 0)
            //
            foreach (var emailId in dto.EmailIds)
            {
                var email = await _emailService.GetEmailByIdAsync(emailId);

                if (email.ContactInfoId != null)
                    throw new Exception("Email belongs to ContactInfo.");

                await _emailService.AssignToCarrierAsync(emailId, carrierId);
            }

            //
            // 11. CREATE NEW PHONES (phoneId = 0)
            //
            foreach (var newPhone in dto.Phones.Where(p => p.PhoneId == 0))
            {
                var createDto = new CreatePhoneDto
                {
                    Number = newPhone.Number,
                    Extension = newPhone.Extension,
                    Type = newPhone.Type,
                    IsPrimary = newPhone.IsPrimary,
                    CountryId = newPhone.CountryId,

                    ContactInfoId = null,
                    CustomerId = null,
                    CarrierId = carrierId
                };

                await _phoneService.CreatePhoneAsync(createDto);
            }

            //
            // 12. ASSIGN EXISTING PHONES (phoneId > 0)
            //
            foreach (var phoneId in dto.PhoneIds)
            {
                var phone = await _phoneService.GetPhoneByIdAsync(phoneId);

                if (phone.ContactInfoId != null)
                    throw new Exception("Phone belongs to ContactInfo.");

                await _phoneService.AssignToCarrierAsync(phoneId, carrierId);
            }

            return carrierId;
        }
    }
}
