using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounts;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.Authority;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierContact;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierStatus;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Insurances.BusinessClaims;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Billing;
using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Insurances;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Extensions.Queryables;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Carriers;
using System.Linq.Expressions;
using static ProducingAPI.Infrastructure.Extensions.NestedObjectSelectors.NestedObjectSelectorExtensions;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Carriers
{
    public class CarrierRepository(ApplicationDbContext context) : BaseRepository<Carrier>(context), ICarrierRepository
    {
        public async Task<List<Carrier>> SearchAsync(string query, int take = 5)
        {
            if (string.IsNullOrWhiteSpace(query))
                return [];

            var term = query.Trim();

            return await _context.Carriers
                .Where(c =>
                    c.Name.Contains(term) ||

                    (c.McNumber != null && c.McNumber.Contains(term)) ||
                    (c.DotNumber != null && c.DotNumber.Contains(term)) ||
                    (c.FederalEIN != null && c.FederalEIN.Contains(term)) ||
                    (c.VatNumber != null && c.VatNumber.Contains(term))

                // Optional (add later if needed)
                // || (c.Status != null && c.Status.StatusName.Contains(term))
                // || (c.CreatedBy != null && 
                //     ((c.CreatedBy.FirstName + " " + c.CreatedBy.LastName).Contains(term)
                //      || c.CreatedBy.Email.Contains(term)))
                )
                .OrderBy(c => c.Name)
                .Take(take)
                .ToListAsync();
        }

        public async Task<PaginatedResult<GetCarrierDto>> GetCarriersPaginatedAsync(CarrierQueryParameters parameters)
        {
            // 1) Build base query
            var query = _context.Carriers
                .AsNoTracking()
                .AsQueryable();

            // 2) Apply entity-specific filters
            // (uncomment or add filters you need)
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.Trim().ToLower();

                query = query.Where(c =>
                    c.Name.ToLower().Contains(term) ||
                    c.FederalEIN.ToLower().Contains(term) ||
                    c.Arb.ToLower().Contains(term) ||
                    c.McNumber.ToLower().Contains(term) ||
                    c.DotNumber.ToLower().Contains(term) ||
                    c.VatNumber.ToLower().Contains(term) ||
                    (c.CreatedBy.FirstName + c.CreatedBy.LastName).ToLower().Contains(term) ||
                    (c.UpdatedBy.FirstName + c.UpdatedBy.LastName).ToLower().Contains(term) ||
                    (c.Status != null && c.Status.StatusName.ToLower().Contains(term)) ||
                    c.Addresses.Any(a => a.Country != null && a.Country.CountryName.ToLower().Contains(term))
                );
            }

            if (!string.IsNullOrWhiteSpace(parameters.Name))
                query = query.Where(c => c.Name.Contains(parameters.Name));

            if (parameters.CarrierStatusId.HasValue)
                query = query.Where(c => c.CarrierStatusId == parameters.CarrierStatusId.Value);

            if (!string.IsNullOrWhiteSpace(parameters.FederalEIN))
                query = query.Where(c => c.FederalEIN.Contains(parameters.FederalEIN));

            if (!string.IsNullOrWhiteSpace(parameters.Arb))
                query = query.Where(c => c.Arb.Contains(parameters.Arb));

            if (!string.IsNullOrWhiteSpace(parameters.McNumber))
                query = query.Where(c => c.McNumber.Contains(parameters.McNumber));

            //if (parameters.DotNumber.HasValue)
            //    query = query.Where(c => c.DotNumber == parameters.DotNumber.Value);
            //if (parameters.DotNumber is > 0)
            //    query = query.Where(c => c.DotNumber == parameters.DotNumber);

            //Was previously int
            //if (parameters.DotNumber.HasValue)
            //{
            //    var dotAsString = parameters.DotNumber.Value.ToString();
            //    query = query.Where(c => c.DotNumber.ToString().Contains(dotAsString));
            //}

            if (!string.IsNullOrWhiteSpace(parameters.DotNumber))
                query = query.Where(c => c.DotNumber.Contains(parameters.DotNumber));

            if (!string.IsNullOrWhiteSpace(parameters.VatNumber))
                query = query.Where(c => c.VatNumber.Contains(parameters.VatNumber));

            // 3) Define your allowed sort fields
            var sortMap = new Dictionary<string, Expression<Func<Carrier, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Name"] = c => c.Name,
                ["CreatedDate"] = c => c.CreatedDate,
                ["LastUpdatedOn"] = c => c.LastUpdatedOn,
                ["CarrierStatusId"] = c => c.CarrierStatusId,
                ["FederalEIN"] = c => c.FederalEIN,
                ["Arb"] = c => c.Arb,
                ["McNumber"] = c => c.McNumber,
                ["DotNumber"] = c => c.DotNumber,
                ["VatNumber"] = c => c.VatNumber,
                ["CreatedBy"] = c => c.CreatedBy.LastName ?? string.Empty,
                ["UpdatedBy"] = c => c.UpdatedBy.LastName ?? string.Empty,
                ["Status"] = c => c.Status.StatusName ?? string.Empty
            };

            // 4) Projection into your DTO
            Expression<Func<Carrier, GetCarrierDto>> projection = c => new GetCarrierDto
            {
                CarrierId = c.CarrierId,
                Name = c.Name,

                CarrierStatusId = c.CarrierStatusId,
                CarrierStatus = c.Status == null ? null : new GetCarrierStatusDto
                {
                    CarrierStatusId = c.Status.CarrierStatusId,
                    StatusName = c.Status.StatusName,
                    Notes = c.Status.Notes
                },

                FederalEIN = c.FederalEIN,
                Arb = c.Arb,
                Type = c.Type,
                McNumber = c.McNumber,
                DotNumber = c.DotNumber,
                VatNumber = c.VatNumber,

                ClaimId = c.ClaimId,
                Claim = c.Claim == null ? null : new GetBusinessClaimDto
                {
                    ClaimId = c.Claim.ClaimId,
                    ClaimName = c.Claim.ClaimName,
                    Description = c.Claim.Description,
                    FaxNumber = c.Claim.FaxNumber,
                    ContactInfoId = c.Claim.ContactInfoId.Value
                },

                BillingId = c.BillingId,
                Billing = c.Billing == null ? null : new GetBillingDto
                {
                    BillingId = c.Billing.BillingId,
                    FaxNumber = c.Billing.FaxNumber,
                    ToName = c.Billing.ToName,
                    CreditLimit = c.Billing.CreditLimit,
                    ThirdParty = c.Billing.ThirdParty,
                    CareOf = c.Billing.CareOf,
                    //NOTE: Review for related entity data involving
                    PaymentTermId = c.Billing.PaymentTermId,
                    BillingAddressId = c.Billing.BillingAddressId,
                    BillingEmailId = c.Billing.BillingEmailId,
                    BillingPhoneId = c.Billing.BillingPhoneId,
                    Instructions = c.Billing.Instructions,
                    CustomerPaysUnloading = c.Billing.CustomerPaysUnloading,
                    BillingContactId = c.Billing.BillingContactId,
                    Deleted = c.Billing.Deleted,
                    CustomerId = c.Billing.CustomerId
                },

                CarrierContacts = c.CarrierContacts.Select(cc => new GetCarrierContactDto
                {
                    CarrierContactId = cc.CarrierContactId,
                    Name = cc.Name,
                    ContactInfoId = cc.ContactInfoId,
                    ContactInfo = cc.ContactInfo == null ? null : new GetContactInfoDto
                    {
                        ContactInfoId = cc.ContactInfo.ContactInfoId,
                        Name = cc.ContactInfo.Name,
                        Title = cc.ContactInfo.Title,
                        NickName = cc.ContactInfo.NickName,
                        DateOfBirth = cc.ContactInfo.DateOfBirth,
                        Emails = cc.ContactInfo.Emails.AsQueryable().Select(EmailSelector()).ToList(),
                        Phones = cc.ContactInfo.Phones.AsQueryable().Select(PhoneSelector()).ToList(),
                    }
                }).ToList(),

                Addresses = c.Addresses.AsQueryable().Select(AddressSelector()).ToList(),
                Emails = c.Emails.AsQueryable().Select(EmailSelector()).ToList(),
                Phones = c.Phones.AsQueryable().Select(PhoneSelector()).ToList(),

                //ContactOwnerId = c.ContactOwnerId,
                //ContactOwner = c.ContactOwner == null ? null : new GetContactOwnerDto
                //{
                //    ContactOwnerId = c.ContactOwner.ContactOwnerId,
                //    Name = c.ContactOwner.Name,
                //    ContactInfoId = c.ContactOwner.ContactInfoId
                //},

                ParentAccountId = c.ParentAccountId,
                ParentAccount = c.ParentAccount == null ? null : new GetAccountDto
                {
                    AccountId = c.ParentAccount.AccountId,
                    Name = c.ParentAccount.Name,
                    Type = c.ParentAccount.Type,
                    AccountDetailId = c.ParentAccount.AccountDetailId
                },

                AuthorityId = c.AuthorityId,
                Authority = c.Authority == null ? null : new GetAuthorityDto
                {
                    AuthorityId = c.Authority.AuthorityId,
                    CommonAuthority = c.Authority.CommonAuthority,
                    ContractAuthority = c.Authority.ContractAuthority
                },

                ImageUrl = c.ImageUrl,

                // collections by id (adjust property names as needed)
                ScacIds = c.Scac.Select(s => s.ScacId).ToList(),
                EquipmentIds = c.Equipments.Select(e => e.EquipmentId).ToList(),
                InsuranceIds = c.Insurances.Select(i => i.InsuranceId).ToList(),   // if string, type matches DTO
                ModeIds = c.Modes.Select(m => m.ModeId).ToList(),
                //CarrierService is identified with ServiceId not CarrierServiceId
                CarrierServiceIds = c.CarrierServices.Select(cs => cs.ServiceId).ToList(),
                AllowedCurrencyIds = c.AllowedCurrencies.Select(ac => ac.AllowedCurrencyId).ToList(),
                OfferContactIds = c.OfferContacts.Select(oc => oc.OfferContactId).ToList(),

                //Base Fields
                CreatedDate = c.CreatedDate,
                LastUpdatedOn = c.LastUpdatedOn,

                CreatedById = c.CreatedById,
                CreatedBy = c.CreatedBy == null ? null : new GetUserDto
                {
                    UserId = c.CreatedBy.UserId,
                    FirstName = c.CreatedBy.FirstName,
                    LastName = c.CreatedBy.LastName,
                    Email = c.CreatedBy.Email,
                    Title = c.CreatedBy.Title,
                    AvatarUrl = c.CreatedBy.AvatarUrl
                    //Add more as needed refer GetUserDto
                },

                UpdatedById = c.UpdatedById,
                UpdatedBy = c.UpdatedBy == null ? null : new GetUserDto
                {
                    UserId = c.UpdatedBy.UserId,
                    FirstName = c.UpdatedBy.FirstName,
                    LastName = c.UpdatedBy.LastName,
                    Email = c.UpdatedBy.Email,
                    Title = c.UpdatedBy.Title,
                    AvatarUrl = c.UpdatedBy.AvatarUrl
                    //Add more as needed refer GetUserDto
                }
            };

            // 5) Delegate paging, sorting, projection to the helper
            return await query.PaginateAsync(
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize,
                sortBy: parameters.SortBy,
                sortDirection: parameters.SortDirection,
                sortSelectors: sortMap,
                projection: projection
            );
        }

        // ContactOwner contactOwner, CarrierContact carrierContact,
        public async Task<int> AddCarrierWithRelatedEntitiesAsync(
            Carrier carrier,
            IEnumerable<int> contactInfoIds,
            BusinessClaim claim,
            Account parentAccount = null,
            Authority authority = null)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (carrier is Core.Domain.Entities.Base.BaseEntity baseEntity)
                    baseEntity.CreatedDate = DateTime.UtcNow;

                await _context.Carriers.AddAsync(carrier);
                await _context.SaveChangesAsync();

                var distinctContactInfoIds = contactInfoIds.Distinct().ToList();
                var carrierContacts = distinctContactInfoIds.Select(contactInfoId => new CarrierContact
                {
                    Name = carrier.Name,
                    CarrierId = carrier.CarrierId,
                    ContactInfoId = contactInfoId
                });

                await _context.CarrierContacts.AddRangeAsync(carrierContacts);

                if (claim != null)
                {
                    if (claim.ClaimId == 0)
                    {
                        if (claim.ContactInfoId == null || claim.ContactInfoId == 0)
                        {
                            claim.ContactInfoId = distinctContactInfoIds.First();
                        }

                        await _context.BusinessClaims.AddAsync(claim);
                    }
                    else
                    {
                        _context.BusinessClaims.Attach(claim);
                        _context.Entry(claim).State = EntityState.Unchanged;
                    }
                }

                if (parentAccount != null)
                {
                    if (parentAccount.AccountId > 0)
                    {
                        _context.Accounts.Attach(parentAccount);
                        _context.Entry(parentAccount).State = EntityState.Unchanged;
                    }
                    else
                    {
                        await _context.Accounts.AddAsync(parentAccount);
                    }
                }

                if (authority != null)
                {
                    if (authority.AuthorityId > 0)
                    {
                        _context.CarrierAuthorities.Attach(authority);
                        _context.Entry(authority).State = EntityState.Unchanged;
                    }
                    else
                    {
                        await _context.CarrierAuthorities.AddAsync(authority);
                    }
                }

                await _context.SaveChangesAsync();

                if (claim?.ClaimId > 0)
                    carrier.ClaimId = claim.ClaimId;

                if (parentAccount?.AccountId > 0)
                    carrier.ParentAccountId = parentAccount.AccountId;

                if (authority?.AuthorityId > 0)
                    carrier.AuthorityId = authority.AuthorityId;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return carrier.CarrierId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<GetCarrierDto?> GetCarrierDetailsAsync(int carrierId)
        {
            return await _context.Carriers
                .AsNoTracking()
                .Where(c => c.CarrierId == carrierId)
                .Select(c => new GetCarrierDto
                {
                    CarrierId = c.CarrierId,
                    Name = c.Name,

                    CarrierStatusId = c.CarrierStatusId,
                    CarrierStatus = c.Status == null ? null : new GetCarrierStatusDto
                    {
                        CarrierStatusId = c.Status.CarrierStatusId,
                        StatusName = c.Status.StatusName,
                        Notes = c.Status.Notes
                    },

                    FederalEIN = c.FederalEIN,
                    Arb = c.Arb,
                    Type = c.Type,
                    McNumber = c.McNumber,
                    DotNumber = c.DotNumber,
                    VatNumber = c.VatNumber,

                    ClaimId = c.ClaimId,
                    Claim = c.Claim == null ? null : new GetBusinessClaimDto
                    {
                        ClaimId = c.Claim.ClaimId,
                        ClaimName = c.Claim.ClaimName,
                        Description = c.Claim.Description,
                        FaxNumber = c.Claim.FaxNumber,
                        ContactInfoId = c.Claim.ContactInfoId.Value
                    },

                    BillingId = c.BillingId,
                    Billing = c.Billing == null ? null : new GetBillingDto
                    {
                        BillingId = c.Billing.BillingId,
                        FaxNumber = c.Billing.FaxNumber,
                        ToName = c.Billing.ToName,
                        CreditLimit = c.Billing.CreditLimit,
                        ThirdParty = c.Billing.ThirdParty,
                        CareOf = c.Billing.CareOf,
                        PaymentTermId = c.Billing.PaymentTermId,
                        BillingAddressId = c.Billing.BillingAddressId,
                        BillingEmailId = c.Billing.BillingEmailId,
                        BillingPhoneId = c.Billing.BillingPhoneId,
                        Instructions = c.Billing.Instructions,
                        CustomerPaysUnloading = c.Billing.CustomerPaysUnloading,
                        BillingContactId = c.Billing.BillingContactId,
                        Deleted = c.Billing.Deleted,
                        CustomerId = c.Billing.CustomerId
                    },

                    ParentAccountId = c.ParentAccountId,
                    ParentAccount = c.ParentAccount == null ? null : new GetAccountDto
                    {
                        AccountId = c.ParentAccount.AccountId,
                        Name = c.ParentAccount.Name,
                        Type = c.ParentAccount.Type,
                        AccountDetailId = c.ParentAccount.AccountDetailId
                    },

                    AuthorityId = c.AuthorityId,
                    Authority = c.Authority == null ? null : new GetAuthorityDto
                    {
                        AuthorityId = c.Authority.AuthorityId,
                        CommonAuthority = c.Authority.CommonAuthority,
                        ContractAuthority = c.Authority.ContractAuthority
                    },

                    Addresses = c.Addresses.AsQueryable().Select(AddressSelector()).ToList(),
                    AddressIds = c.Addresses.Select(a => a.AddressId).ToList(),
                    Emails = c.Emails.AsQueryable().Select(EmailSelector()).ToList(),
                    EmailIds = c.Emails.Select(e => e.EmailId).ToList(),
                    Phones = c.Phones.AsQueryable().Select(PhoneSelector()).ToList(),
                    PhoneIds = c.Phones.Select(p => p.PhoneId).ToList(),

                    CarrierContacts = c.CarrierContacts.Select(cc => new GetCarrierContactDto
                    {
                        CarrierContactId = cc.CarrierContactId,
                        Name = cc.Name,
                        ContactInfoId = cc.ContactInfoId,
                        ContactInfo = cc.ContactInfo == null ? null : new GetContactInfoDto
                        {
                            ContactInfoId = cc.ContactInfo.ContactInfoId,
                            Name = cc.ContactInfo.Name,
                            Title = cc.ContactInfo.Title,
                            NickName = cc.ContactInfo.NickName,
                            DateOfBirth = cc.ContactInfo.DateOfBirth,
                            Emails = cc.ContactInfo.Emails
                                .AsQueryable()
                                .Select(EmailSelector())
                                .ToList(),

                            Phones = cc.ContactInfo.Phones
                                .AsQueryable()
                                .Select(PhoneSelector())
                                .ToList(),
                        }
                    }).ToList(),

                    ImageUrl = c.ImageUrl,
                    CreatedDate = c.CreatedDate,
                    LastUpdatedOn = c.LastUpdatedOn,

                    CreatedById = c.CreatedById,
                    CreatedBy = c.CreatedBy == null ? null : new GetUserDto
                    {
                        UserId = c.CreatedBy.UserId,
                        FirstName = c.CreatedBy.FirstName,
                        LastName = c.CreatedBy.LastName,
                        Email = c.CreatedBy.Email,
                        Title = c.CreatedBy.Title,
                        AvatarUrl = c.CreatedBy.AvatarUrl
                    },

                    UpdatedById = c.UpdatedById,
                    UpdatedBy = c.UpdatedBy == null ? null : new GetUserDto
                    {
                        UserId = c.UpdatedBy.UserId,
                        FirstName = c.UpdatedBy.FirstName,
                        LastName = c.UpdatedBy.LastName,
                        Email = c.UpdatedBy.Email,
                        Title = c.UpdatedBy.Title,
                        AvatarUrl = c.UpdatedBy.AvatarUrl
                    },

                    ScacIds = c.Scac.Select(s => s.ScacId).ToList(),
                    EquipmentIds = c.Equipments.Select(e => e.EquipmentId).ToList(),
                    InsuranceIds = c.Insurances.Select(i => i.InsuranceId).ToList(),
                    ModeIds = c.Modes.Select(m => m.ModeId).ToList(),
                    CarrierServiceIds = c.CarrierServices.Select(cs => cs.ServiceId).ToList(),
                    AllowedCurrencyIds = c.AllowedCurrencies.Select(ac => ac.AllowedCurrencyId).ToList(),
                    OfferContactIds = c.OfferContacts.Select(oc => oc.OfferContactId).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task UpdateCarrierWithRelationsAsync(
            Carrier carrier,
            IEnumerable<int>? contactInfoIds,
            IEnumerable<int>? addressIds,
            IEnumerable<int>? emailIds,
            IEnumerable<int>? phoneIds)
        {
            using var tx = await _context.Database.BeginTransactionAsync();

            try
            {
                _context.Carriers.Update(carrier);
                await _context.SaveChangesAsync();

                if (contactInfoIds != null)
                {
                    var requestedIds = contactInfoIds.Distinct().ToList();
                    var existingIds = await _context.CarrierContacts
                        .Where(cc => cc.CarrierId == carrier.CarrierId)
                        .Select(cc => cc.ContactInfoId)
                        .ToListAsync();

                    var toAdd = requestedIds.Except(existingIds);
                    var toRemove = existingIds.Except(requestedIds);

                    if (toRemove.Any())
                    {
                        var linksToRemove = _context.CarrierContacts
                            .Where(cc => cc.CarrierId == carrier.CarrierId && toRemove.Contains(cc.ContactInfoId));

                        _context.CarrierContacts.RemoveRange(linksToRemove);
                        await _context.SaveChangesAsync();
                    }

                    if (toAdd.Any())
                    {
                        await _context.CarrierContacts.AddRangeAsync(
                            toAdd.Select(contactInfoId => new CarrierContact
                            {
                                CarrierId = carrier.CarrierId,
                                ContactInfoId = contactInfoId,
                                Name = carrier.Name
                            })
                        );
                        await _context.SaveChangesAsync();
                    }
                }

                if (addressIds != null)
                {
                    var existingIds = await _context.Addresses
                        .Where(a => a.CarrierId == carrier.CarrierId)
                        .Select(a => a.AddressId)
                        .ToListAsync();

                    foreach (var id in addressIds.Except(existingIds))
                        await _context.Addresses
                            .Where(a => a.AddressId == id)
                            .ExecuteUpdateAsync(s => s.SetProperty(a => a.CarrierId, carrier.CarrierId));

                    foreach (var id in existingIds.Except(addressIds))
                        await _context.Addresses
                            .Where(a => a.AddressId == id)
                            .ExecuteUpdateAsync(s => s.SetProperty(a => a.CarrierId, (int?)null));
                }

                if (emailIds != null)
                {
                    var existingIds = await _context.Emails
                        .Where(e => e.CarrierId == carrier.CarrierId)
                        .Select(e => e.EmailId)
                        .ToListAsync();

                    foreach (var id in emailIds.Except(existingIds))
                        await _context.Emails
                            .Where(e => e.EmailId == id)
                            .ExecuteUpdateAsync(s => s.SetProperty(e => e.CarrierId, carrier.CarrierId));

                    foreach (var id in existingIds.Except(emailIds))
                        await _context.Emails
                            .Where(e => e.EmailId == id)
                            .ExecuteUpdateAsync(s => s.SetProperty(e => e.CarrierId, (int?)null));
                }

                if (phoneIds != null)
                {
                    var existingIds = await _context.Phones
                        .Where(p => p.CarrierId == carrier.CarrierId)
                        .Select(p => p.PhoneId)
                        .ToListAsync();

                    foreach (var id in phoneIds.Except(existingIds))
                        await _context.Phones
                            .Where(p => p.PhoneId == id)
                            .ExecuteUpdateAsync(s => s.SetProperty(p => p.CarrierId, carrier.CarrierId));

                    foreach (var id in existingIds.Except(phoneIds))
                        await _context.Phones
                            .Where(p => p.PhoneId == id)
                            .ExecuteUpdateAsync(s => s.SetProperty(p => p.CarrierId, (int?)null));
                }

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<List<Address>> GetAddressesByCarrierIdAsync(int carrierId)
        {
            return await _context.Addresses
                .Where(a => a.CarrierId == carrierId)
                .ToListAsync();
        }

        public async Task<List<Email>> GetEmailsByCarrierIdAsync(int carrierId)
        {
            return await _context.Emails
                .Where(e => e.CarrierId == carrierId)
                .ToListAsync();
        }

        public async Task<List<Phone>> GetPhonesByCarrierIdAsync(int carrierId)
        {
            return await _context.Phones
                .Where(p => p.CarrierId == carrierId)
                .ToListAsync();
        }

    }
}
