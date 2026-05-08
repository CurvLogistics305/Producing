using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerContact;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerRole;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerStatus;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Domain.Enums;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Extensions.Queryables;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers;
using System.Linq;
using System.Linq.Expressions;
using static ProducingAPI.Infrastructure.Extensions.NestedObjectSelectors.NestedObjectSelectorExtensions;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Customers
{
    public class CustomerRepository(ApplicationDbContext context) : BaseRepository<Customer>(context), ICustomerRepository
    {
        public async Task<List<Customer>> SearchAsync(string query, int take = 5)
        {
            if (string.IsNullOrWhiteSpace(query))
                return [];

            var term = query.Trim().ToLower();

            return await _context.Customers
                .Where(c =>
                    c.Name.ToLower().Contains(term) ||
                    c.TaxId.ToLower().Contains(term)
                )
                .OrderBy(c => c.Name)
                .Take(take)
                .ToListAsync();
        }

        public async Task<List<GetCustomerDto>> GetCustomersByRolesAsync(int[]? roleIds)
        {
            var query = _context.Customers.AsNoTracking().AsQueryable();

            if (roleIds != null && roleIds.Length != 0)
                query = query.Where(c =>
                    c.CustomerRoles.Any(cr => roleIds.Contains(cr.CustomerRoleId)));
            
            return await query
                .OrderBy(c => c.Name)
                .Select(c => new GetCustomerDto
                {
                    CustomerId = c.CustomerId,
                    Name = c.Name,
                    ImageUrl = c.ImageUrl,
                    RoleIds = c.CustomerRoles.Select(cr => cr.CustomerRoleId).ToList()
                })
                .ToListAsync();
        }

        public async Task<GetCustomerDto?> GetCustomerDetailsByIdAsync(int customerId)
        {
            return await _context.Customers
                .AsNoTracking()
                .Where(c => c.CustomerId == customerId)
                .Select(c => new GetCustomerDto
                {
                    CustomerId = c.CustomerId,
                    Name = c.Name,
                    RoleIds = c.CustomerRoles.Select(cr => cr.CustomerRoleId).ToList(),
                    Roles = c.CustomerRoles.Select(cr => new GetCustomerRoleDto
                    {
                        CustomerRoleId = cr.Role.CustomerRoleId,
                        Name = cr.Role.Name
                    }).ToList(),
                    TaxId = c.TaxId,
                    Balance = c.Balance,
                    CustomerStatusId = c.CustomerStatusId,
                    CustomerStatus = c.CustomerStatus == null ? null : new GetCustomerStatusDto
                    {
                        CustomerStatusId = c.CustomerStatus.CustomerStatusId,
                        StatusName = c.CustomerStatus.StatusName,
                        Notes = c.CustomerStatus.Notes
                    },
                    PaysUnloading = c.PaysUnloading,
                    AutoInvoice = c.AutoInvoice,
                    InvoiceWithoutDocument = c.InvoiceWithoutDocument,
                    ExtraInformation = c.ExtraInformation,
                    ParentAccountId = c.ParentAccountId,
                    ImageUrl = c.ImageUrl,
                    CustomerContacts = c.CustomerContacts.Select(cc => new GetCustomerContactDto
                    {
                        CustomerContactId = cc.CustomerContactId,
                        Name = cc.Name,
                        ContactInfoId = cc.ContactInfoId,
                        ContactInfo = cc.ContactInfo == null ? null : new GetContactInfoDto
                        {
                            ContactInfoId = cc.ContactInfo.ContactInfoId,
                            Name = cc.ContactInfo.Name,
                            Title = cc.ContactInfo.Title,
                            NickName = cc.ContactInfo.NickName,
                            DateOfBirth = cc.ContactInfo.DateOfBirth
                        }
                    }).ToList(),
                    ContactInfoIds = c.CustomerContacts.Select(cc => cc.ContactInfoId).Distinct().ToList(),
                    Addresses = c.Addresses.AsQueryable().Select(AddressSelector()).ToList(),
                    AddressIds = c.Addresses.Select(a => a.AddressId).ToList(),
                    Emails = c.Emails.AsQueryable().Select(EmailSelector()).ToList(),
                    EmailIds = c.Emails.Select(e => e.EmailId).ToList(),
                    Phones = c.Phones.AsQueryable().Select(PhoneSelector()).ToList(),
                    PhoneIds = c.Phones.Select(p => p.PhoneId).ToList(),
                    CommissionIds = c.Commissions.Select(x => x.CommissionId).ToList(),
                    BillingIds = c.Billings.Select(x => x.BillingId).ToList(),
                    AllowedCurrencyIds = c.AllowedCurrencies.Select(x => x.AllowedCurrencyId).ToList(),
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
                    }
                })
                .FirstOrDefaultAsync();
        }

        public async Task<PaginatedResult<GetCustomerDto>> GetCustomersPaginatedAsync(CustomerQueryParameters parameters)
        {
            // 1) Build base query
            var query = _context.Customers
                .AsNoTracking()
                .AsQueryable();

            // 2) Apply entity-specific filters
            // (uncomment or add filters you need)
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.Trim().ToLower();

                query = query.Where(c =>
                    c.Name.ToLower().Contains(term) ||
                    c.TaxId.ToLower().Contains(term) ||
                    (c.CreatedBy.FirstName + c.CreatedBy.LastName).ToLower().Contains(term) ||
                    (c.UpdatedBy.FirstName + c.UpdatedBy.LastName).ToLower().Contains(term) ||
                    (c.CustomerStatus != null && c.CustomerStatus.StatusName.ToLower().Contains(term)) ||
                    c.Emails.Any(e => e.EmailAddress.ToLower().Contains(term)) ||
                    c.Phones.Any(p => p.Number.ToLower().Contains(term)) ||
                    c.Addresses.Any(a => a.Country != null && a.Country.CountryName.ToLower().Contains(term))
                );

                //c.CustomerPO.ToLower().Contains(term) ||
            }

            if (!string.IsNullOrWhiteSpace(parameters.Name))
                query = query.Where(c => c.Name.Contains(parameters.Name));

            if (parameters.CustomerStatusId.HasValue)
                query = query.Where(c => c.CustomerStatusId == parameters.CustomerStatusId.Value);

            //if (!string.IsNullOrWhiteSpace(parameters.CustomerPO))
            //    query = query.Where(c => c.CustomerPO.Contains(parameters.CustomerPO));

            if (!string.IsNullOrWhiteSpace(parameters.TaxId))
                query = query.Where(c => c.TaxId.Contains(parameters.TaxId));

            if (parameters.CountryId.HasValue)
                query = query.Where(c => c.Addresses.Any(a => a.IsPrimary && a.Country != null && a.Country.CountryId == parameters.CountryId.Value));

            // 3) Define your allowed sort fields
            var sortMap = new Dictionary<string, Expression<Func<Customer, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Name"] = c => c.Name,
                ["CreatedDate"] = c => c.CreatedDate,
                ["LastUpdatedOn"] = c => c.LastUpdatedOn,
                ["CustomerStatusId"] = c => c.CustomerStatusId,
                ["TaxId"] = c => c.TaxId,
                ["CreatedBy"] = c => c.CreatedBy.LastName ?? string.Empty,
                ["UpdatedBy"] = c => c.UpdatedBy.LastName ?? string.Empty,
                ["Status"] = c => c.CustomerStatus.StatusName ?? string.Empty
            };

            // 4) Projection into your DTO
            Expression<Func<Customer, GetCustomerDto>> projection = c => new GetCustomerDto
            {
                CustomerId = c.CustomerId,
                Name = c.Name,
                //Roles = c.Roles,
                RoleIds = c.CustomerRoles.Select(cr => cr.CustomerRoleId).ToList(),
                TaxId = c.TaxId,

                Balance = c.Balance,

                CustomerStatusId = c.CustomerStatusId,
                CustomerStatus = c.CustomerStatus == null ? null : new GetCustomerStatusDto
                {
                    CustomerStatusId = c.CustomerStatusId,
                    StatusName = c.CustomerStatus.StatusName,
                    Notes = c.CustomerStatus.Notes
                },
                
                PaysUnloading = c.PaysUnloading,
                AutoInvoice = c.AutoInvoice,
                InvoiceWithoutDocument = c.InvoiceWithoutDocument,
                ExtraInformation = c.ExtraInformation,

                Addresses = c.Addresses.AsQueryable().Select(AddressSelector()).ToList(),
                Emails = c.Emails.AsQueryable().Select(EmailSelector()).ToList(),
                Phones = c.Phones.AsQueryable().Select(PhoneSelector()).ToList(),

                //ContactOwnerId = c.ContactOwnerId,
                ParentAccountId = c.ParentAccountId,

                //CustomerPO = c.CustomerPO,
                ImageUrl = c.ImageUrl,

                CommissionIds = c.Commissions.Select(x => x.CommissionId).ToList(),
                //CustomerGroupIds = c.CustomerGroups.Select(x => x.CustomerGroupId).ToList(),
                BillingIds = c.Billings.Select(x => x.BillingId).ToList(),
                AllowedCurrencyIds = c.AllowedCurrencies.Select(x => x.AllowedCurrencyId).ToList(),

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

        public async Task<PaginatedResult<GetCustomerDto>> GetShippersPaginatedAsync(CustomerQueryParameters parameters)
        {
            const int SHIPPER_ROLE_ID = 2; // 2 FOR SHIPPER, CHANGE BASED ON DB

            // 1) Base query: only customers that include the shipper role
            var query = _context.Customers
                .AsNoTracking()
                .Where(c => c.CustomerRoles.Any(r => r.CustomerRoleId == SHIPPER_ROLE_ID))
                .AsQueryable();

            // 2) Apply search filters (same as GetCustomersPaginatedAsync)
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.Trim().ToLower();

                query = query.Where(c =>
                    c.Name.ToLower().Contains(term) ||
                    c.TaxId.ToLower().Contains(term) ||
                    (c.CreatedBy.FirstName + c.CreatedBy.LastName).ToLower().Contains(term) ||
                    (c.UpdatedBy.FirstName + c.UpdatedBy.LastName).ToLower().Contains(term) ||
                    (c.CustomerStatus != null && c.CustomerStatus.StatusName.ToLower().Contains(term)) ||
                    c.Emails.Any(e => e.EmailAddress.ToLower().Contains(term)) ||
                    c.Phones.Any(p => p.Number.ToLower().Contains(term)) ||
                    c.Addresses.Any(a => a.Country != null && a.Country.CountryName.ToLower().Contains(term))
                );
            }

            if (!string.IsNullOrWhiteSpace(parameters.Name))
                query = query.Where(c => c.Name.Contains(parameters.Name));

            if (parameters.CustomerStatusId.HasValue)
                query = query.Where(c => c.CustomerStatusId == parameters.CustomerStatusId.Value);

            if (!string.IsNullOrWhiteSpace(parameters.TaxId))
                query = query.Where(c => c.TaxId.Contains(parameters.TaxId));

            if (parameters.CountryId.HasValue)
                query = query.Where(c => c.Addresses.Any(a => a.IsPrimary && a.Country != null && a.Country.CountryId == parameters.CountryId.Value));

            // 3) Same sorting map
            var sortMap = new Dictionary<string, Expression<Func<Customer, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Name"] = c => c.Name,
                ["CreatedDate"] = c => c.CreatedDate,
                ["LastUpdatedOn"] = c => c.LastUpdatedOn,
                ["CustomerStatusId"] = c => c.CustomerStatusId,
                ["TaxId"] = c => c.TaxId,
                ["CreatedBy"] = c => c.CreatedBy.LastName ?? string.Empty,
                ["UpdatedBy"] = c => c.UpdatedBy.LastName ?? string.Empty,
                ["Status"] = c => c.CustomerStatus.StatusName ?? string.Empty
            };

            // 4) Same projection as GetCustomersPaginatedAsync
            Expression<Func<Customer, GetCustomerDto>> projection = c => new GetCustomerDto
            {
                CustomerId = c.CustomerId,
                Name = c.Name,
                RoleIds = c.CustomerRoles.Select(cr => cr.CustomerRoleId).ToList(),
                TaxId = c.TaxId,

                Balance = c.Balance,

                CustomerStatusId = c.CustomerStatusId,
                CustomerStatus = c.CustomerStatus == null ? null : new GetCustomerStatusDto
                {
                    CustomerStatusId = c.CustomerStatusId,
                    StatusName = c.CustomerStatus.StatusName,
                    Notes = c.CustomerStatus.Notes
                },

                PaysUnloading = c.PaysUnloading,
                AutoInvoice = c.AutoInvoice,
                InvoiceWithoutDocument = c.InvoiceWithoutDocument,
                ExtraInformation = c.ExtraInformation,

                Addresses = c.Addresses.AsQueryable().Select(AddressSelector()).ToList(),
                Emails = c.Emails.AsQueryable().Select(EmailSelector()).ToList(),
                Phones = c.Phones.AsQueryable().Select(PhoneSelector()).ToList(),

                ParentAccountId = c.ParentAccountId,
                ImageUrl = c.ImageUrl,

                CommissionIds = c.Commissions.Select(x => x.CommissionId).ToList(),
                BillingIds = c.Billings.Select(x => x.BillingId).ToList(),
                AllowedCurrencyIds = c.AllowedCurrencies.Select(x => x.AllowedCurrencyId).ToList(),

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
                }
            };

            // 5) Delegate paging/sorting to your helper
            return await query.PaginateAsync(
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize,
                sortBy: parameters.SortBy,
                sortDirection: parameters.SortDirection,
                sortSelectors: sortMap,
                projection: projection
            );
        }

        public async Task<PaginatedResult<GetCustomerDto>> GetGrowersPaginatedAsync(CustomerQueryParameters parameters)
        {
            const int GROWER_ROLE_ID = 4; // 4 FOR GROWER, CHANGE BASED ON DB

            // 1) Base query: only customers that include the grower role
            var query = _context.Customers
                .AsNoTracking()
                .Where(c => c.CustomerRoles.Any(r => r.CustomerRoleId == GROWER_ROLE_ID))
                .AsQueryable();

            // 2) Apply search filters (same as GetCustomersPaginatedAsync)
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.Trim().ToLower();

                query = query.Where(c =>
                    c.Name.ToLower().Contains(term) ||
                    c.TaxId.ToLower().Contains(term) ||
                    (c.CreatedBy.FirstName + c.CreatedBy.LastName).ToLower().Contains(term) ||
                    (c.UpdatedBy.FirstName + c.UpdatedBy.LastName).ToLower().Contains(term) ||
                    (c.CustomerStatus != null && c.CustomerStatus.StatusName.ToLower().Contains(term)) ||
                    c.Emails.Any(e => e.EmailAddress.ToLower().Contains(term)) ||
                    c.Phones.Any(p => p.Number.ToLower().Contains(term)) ||
                    c.Addresses.Any(a => a.Country != null && a.Country.CountryName.ToLower().Contains(term))
                );
            }

            if (!string.IsNullOrWhiteSpace(parameters.Name))
                query = query.Where(c => c.Name.Contains(parameters.Name));

            if (parameters.CustomerStatusId.HasValue)
                query = query.Where(c => c.CustomerStatusId == parameters.CustomerStatusId.Value);

            if (!string.IsNullOrWhiteSpace(parameters.TaxId))
                query = query.Where(c => c.TaxId.Contains(parameters.TaxId));

            if (parameters.CountryId.HasValue)
                query = query.Where(c => c.Addresses.Any(a => a.IsPrimary && a.Country != null && a.Country.CountryId == parameters.CountryId.Value));

            // 3) Same sorting map
            var sortMap = new Dictionary<string, Expression<Func<Customer, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Name"] = c => c.Name,
                ["CreatedDate"] = c => c.CreatedDate,
                ["LastUpdatedOn"] = c => c.LastUpdatedOn,
                ["CustomerStatusId"] = c => c.CustomerStatusId,
                ["TaxId"] = c => c.TaxId,
                ["CreatedBy"] = c => c.CreatedBy.LastName ?? string.Empty,
                ["UpdatedBy"] = c => c.UpdatedBy.LastName ?? string.Empty,
                ["Status"] = c => c.CustomerStatus.StatusName ?? string.Empty
            };

            // 4) Same projection as GetCustomersPaginatedAsync
            Expression<Func<Customer, GetCustomerDto>> projection = c => new GetCustomerDto
            {
                CustomerId = c.CustomerId,
                Name = c.Name,
                RoleIds = c.CustomerRoles.Select(cr => cr.CustomerRoleId).ToList(),
                TaxId = c.TaxId,

                Balance = c.Balance,

                CustomerStatusId = c.CustomerStatusId,
                CustomerStatus = c.CustomerStatus == null ? null : new GetCustomerStatusDto
                {
                    CustomerStatusId = c.CustomerStatusId,
                    StatusName = c.CustomerStatus.StatusName,
                    Notes = c.CustomerStatus.Notes
                },

                PaysUnloading = c.PaysUnloading,
                AutoInvoice = c.AutoInvoice,
                InvoiceWithoutDocument = c.InvoiceWithoutDocument,
                ExtraInformation = c.ExtraInformation,

                Addresses = c.Addresses.AsQueryable().Select(AddressSelector()).ToList(),
                Emails = c.Emails.AsQueryable().Select(EmailSelector()).ToList(),
                Phones = c.Phones.AsQueryable().Select(PhoneSelector()).ToList(),

                ParentAccountId = c.ParentAccountId,
                ImageUrl = c.ImageUrl,

                CommissionIds = c.Commissions.Select(x => x.CommissionId).ToList(),
                BillingIds = c.Billings.Select(x => x.BillingId).ToList(),
                AllowedCurrencyIds = c.AllowedCurrencies.Select(x => x.AllowedCurrencyId).ToList(),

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
                }
            };

            // 5) Delegate paging/sorting to your helper
            return await query.PaginateAsync(
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize,
                sortBy: parameters.SortBy,
                sortDirection: parameters.SortDirection,
                sortSelectors: sortMap,
                projection: projection
            );
        }

        //ContactOwner contactOwner,
        public async Task<int> AddCustomerWithRelatedEntitiesAsync(
            Customer customer,
            IEnumerable<int> contactInfoIds,
            Account account = null)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Add Customer first
                //await _context.Customers.AddAsync(customer);
                await AddAsync(customer);
                //await _context.SaveChangesAsync();

                // Create many CustomerContacts from ContactInfoIds
                var distinctContactInfoIds = contactInfoIds.Distinct().ToList();

                foreach (var contactInfoId in distinctContactInfoIds)
                {
                    var cc = new CustomerContact
                    {
                        Name = customer.Name, // or some default; later you can extend DTO to have names
                        CustomerId = customer.CustomerId,
                        ContactInfoId = contactInfoId
                    };

                    await _context.CustomerContacts.AddAsync(cc);
                }
                await _context.SaveChangesAsync();

                // ContactOwner — already constructed in service with desired ContactInfoId
                //contactOwner.CustomerId = customer.CustomerId;

                //await _context.ContactOwners.AddAsync(contactOwner);
                //await _context.SaveChangesAsync();

                //customer.ContactOwnerId = contactOwner.ContactOwnerId;
                //await _context.SaveChangesAsync();

                if (account != null)
                {
                    await _context.Accounts.AddAsync(account);
                    await _context.SaveChangesAsync();
                    customer.ParentAccountId = account.AccountId;
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return customer.CustomerId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task UpdateCustomerWithRelationsAsync(
            Customer customer,
            IEnumerable<int>? contactInfoIds,
            IEnumerable<int>? addressIds,
            IEnumerable<int>? emailIds,
            IEnumerable<int>? phoneIds,
            IEnumerable<int>? roleIds)
        {
            using var tx = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Update customer core
                _context.Customers.Update(customer);
                await _context.SaveChangesAsync();

                // 2. Roles (replace = safe)
                if (roleIds != null)
                {
                    var existingRoles = _context.CustomerCustomerRoles
                        .Where(x => x.CustomerId == customer.CustomerId);

                    _context.CustomerCustomerRoles.RemoveRange(existingRoles);

                    await _context.CustomerCustomerRoles.AddRangeAsync(
                        roleIds.Select(rid => new CustomerCustomerRole
                        {
                            CustomerId = customer.CustomerId,
                            CustomerRoleId = rid
                        })
                    );

                    await _context.SaveChangesAsync();
                }

                // 3. Contact links (replace via diff)
                if (contactInfoIds != null)
                {
                    var requestedIds = contactInfoIds.Distinct().ToList();
                    var existingIds = await _context.CustomerContacts
                        .Where(cc => cc.CustomerId == customer.CustomerId)
                        .Select(cc => cc.ContactInfoId)
                        .ToListAsync();

                    var toAdd = requestedIds.Except(existingIds);
                    var toRemove = existingIds.Except(requestedIds);

                    if (toRemove.Any())
                    {
                        var linksToRemove = _context.CustomerContacts
                            .Where(cc => cc.CustomerId == customer.CustomerId && toRemove.Contains(cc.ContactInfoId));

                        _context.CustomerContacts.RemoveRange(linksToRemove);
                        await _context.SaveChangesAsync();
                    }

                    if (toAdd.Any())
                    {
                        await _context.CustomerContacts.AddRangeAsync(
                            toAdd.Select(contactInfoId => new CustomerContact
                            {
                                CustomerId = customer.CustomerId,
                                ContactInfoId = contactInfoId,
                                Name = customer.Name
                            })
                        );
                        await _context.SaveChangesAsync();
                    }
                }

                // 4. Addresses (DIFF BASED)
                if (addressIds != null)
                {
                    var existingIds = await _context.Addresses
                        .Where(a => a.CustomerId == customer.CustomerId)
                        .Select(a => a.AddressId)
                        .ToListAsync();

                    var toAdd = addressIds.Except(existingIds);
                    var toRemove = existingIds.Except(addressIds);

                    foreach (var id in toAdd)
                        await _context.Addresses
                            .Where(a => a.AddressId == id)
                            .ExecuteUpdateAsync(s => s.SetProperty(a => a.CustomerId, customer.CustomerId));

                    foreach (var id in toRemove)
                        await _context.Addresses
                            .Where(a => a.AddressId == id)
                            .ExecuteUpdateAsync(s =>
                                s.SetProperty(a => a.CustomerId, (int?)null)
                            );
                }

                // 5. Emails (same pattern)
                if (emailIds != null)
                {
                    var existingIds = await _context.Emails
                        .Where(e => e.CustomerId == customer.CustomerId)
                        .Select(e => e.EmailId)
                        .ToListAsync();

                    foreach (var id in emailIds.Except(existingIds))
                        await _context.Emails
                            .Where(e => e.EmailId == id)
                            .ExecuteUpdateAsync(s => s.SetProperty(e => e.CustomerId, customer.CustomerId));

                    foreach (var id in existingIds.Except(emailIds))
                        await _context.Emails
                            .Where(e => e.EmailId == id)
                            .ExecuteUpdateAsync(s =>
                                s.SetProperty(e => e.CustomerId, (int?)null)
                            );
                }

                // 6. Phones (same)
                if (phoneIds != null)
                {
                    var existingIds = await _context.Phones
                        .Where(p => p.CustomerId == customer.CustomerId)
                        .Select(p => p.PhoneId)
                        .ToListAsync();

                    foreach (var id in phoneIds.Except(existingIds))
                        await _context.Phones
                            .Where(p => p.PhoneId == id)
                            .ExecuteUpdateAsync(s => s.SetProperty(p => p.CustomerId, customer.CustomerId));

                    foreach (var id in existingIds.Except(phoneIds))
                        await _context.Phones
                            .Where(p => p.PhoneId == id)
                            .ExecuteUpdateAsync(s =>
                                s.SetProperty(p => p.CustomerId, (int?)null)
                            );
                }

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        //Related CI
        public async Task<List<Address>> GetAddressesByCustomerIdAsync(int customerId)
        {
            return await _context.Addresses
                .Where(a => a.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<List<Email>> GetEmailsByCustomerIdAsync(int customerId)
        {
            return await _context.Emails
                .Where(e => e.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<List<Phone>> GetPhonesByCustomerIdAsync(int customerId)
        {
            return await _context.Phones
                .Where(p => p.CustomerId == customerId)
                .ToListAsync();
        }
    }
}
//public async Task<int> AddCustomerWithRelatedEntitiesAsyncOLD(
//    Customer customer,
//    CustomerContact customerContact,
//    ContactOwner contactOwner,
//    Account account = null)
//{
//    using var transaction = await _context.Database.BeginTransactionAsync();

//    try
//    {
//        // Add ContactInfo
//        customerContact.ContactInfoId = customer.ContactInfoId;
//        contactOwner.ContactInfoId = customer.ContactInfoId;
//        customer.ContactInfoId = customer.ContactInfoId;

//        // Add CustomerContact
//        await _context.CustomerContacts.AddAsync(customerContact);
//        await _context.SaveChangesAsync();
//        customer.CustomerContactId = customerContact.CustomerContactId;

//        // Add ContactOwner
//        await _context.ContactOwners.AddAsync(contactOwner);
//        await _context.SaveChangesAsync();
//        customer.ContactOwnerId = contactOwner.ContactOwnerId;

//        // Add Account (if provided)
//        if (account != null)
//        {
//            await _context.Accounts.AddAsync(account);
//            await _context.SaveChangesAsync();
//            customer.ParentAccountId = account.AccountId;
//        }

//        // Add Customer
//        //SERVICE METHOD - WRONG
//        //await _context.Customers.AddAsync(customer);
//        //await _context.SaveChangesAsync();

//        //USE BASE-REPO METHOD
//        await AddAsync(customer);

//        // Commit transaction
//        await transaction.CommitAsync();

//        return customer.CustomerId;
//    }
//    catch
//    {
//        await transaction.RollbackAsync();
//        throw;
//    }
//}
