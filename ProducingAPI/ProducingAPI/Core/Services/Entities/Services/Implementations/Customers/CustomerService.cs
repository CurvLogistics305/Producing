using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Phone;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CreditBalance;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.GlobalSearch;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Domain.Enums;


//using ProducingAPI.Core.Services.BaseEntityService;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Entities.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.LookUps.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Core.Services.Validators;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Customers
{
    public class CustomerService(ICustomerRepository customerRepository,
            ICustomerRoleLookUpService customerRoleLookUpService,
            ICustomerCustomerRoleService customerCustomerRoleService,
            IContactInfoService contactInfoService,
            ICustomerContactService customerContactService,
            IAddressService addressService,
            IEmailService emailService,
            IPhoneService phoneService
        ) : ICustomerService//BaseEntityService<Customer>,
    {
        private readonly ICustomerRepository _customerRepository = customerRepository;
        private readonly ICustomerRoleLookUpService _customerRoleLookUpService = customerRoleLookUpService;
        private readonly ICustomerCustomerRoleService _customerCustomerRoleService = customerCustomerRoleService;
        private readonly IContactInfoService _contactInfoService = contactInfoService;
        private readonly ICustomerContactService _customerContactService = customerContactService;
        private readonly IAddressService _addressService = addressService;
        private readonly IEmailService _emailService = emailService;
        private readonly IPhoneService _phoneService = phoneService;

        public async Task<List<SearchItemDto>> SearchAsync(string query)
        {
            var customers = await _customerRepository.SearchAsync(query, 10);

            return [.. customers.Select(c => new SearchItemDto
            {
                Id = c.CustomerId,
                Label = c.Name,
                SubLabel = c.TaxId,
                Type = "Customer",
                Route = $"/customers/view/{c.CustomerId}"
            })];
        }

        public async Task<GetCustomerDto> GetCustomerByIdAsync(int customerId)
        {
            return await _customerRepository.GetCustomerDetailsByIdAsync(customerId) ??
                throw new Exception("Customer not found");
        }

        public async Task<List<GetEmailDto>> GetAllEmailsAsync(int customerId)
        {
            var directEmails = await _emailService.GetEmailsByCustomerIdAsync(customerId);

            var contacts = await _customerContactService.GetCustomerContactsByCustomerIdAsync(customerId);
            var contactEmails = contacts
                .Where(c => c.ContactInfo?.Emails != null)
                .SelectMany(c => c.ContactInfo.Emails);

            return directEmails
                .Concat(contactEmails)
                .GroupBy(e => e.EmailAddress.ToLowerInvariant())
                .Select(g => g.OrderByDescending(e => e.IsPrimary).First())
                .ToList();
        }

        public async Task<PaginatedResult<GetCustomerDto>> GetCustomersPaginatedAsync(CustomerQueryParameters parameters)
        {
            return await _customerRepository.GetCustomersPaginatedAsync(parameters);
        }

        public async Task<PaginatedResult<GetCustomerDto>> GetShippersAsync(CustomerQueryParameters parameters)
        {
            return await _customerRepository.GetShippersPaginatedAsync(parameters);
        }

        public async Task<PaginatedResult<GetCustomerDto>> GetGrowersAsync(CustomerQueryParameters parameters)
        {
            return await _customerRepository.GetGrowersPaginatedAsync(parameters);
        }

        public async Task<List<GetCustomerDto>> GetCustomersAsync(int[]? roles)
        {
            return await _customerRepository.GetCustomersByRolesAsync(roles);
        }

        //NOTE: TO BE IGNORED
        public async Task<List<GetCustomerDto>> GetAllCustomersAsync()
        {
            var customers = await _customerRepository.GetAllAsync();

            var result = new List<GetCustomerDto>();

            foreach (var customer in customers)
            {
                var contacts = await _customerContactService
                    .GetCustomerContactsByCustomerIdAsync(customer.CustomerId);

                result.Add(new GetCustomerDto
                {
                    CustomerId = customer.CustomerId,
                    Name = customer.Name,
                    //NOTE: FIX
                    //Roles = customer.Roles
                    TaxId = customer.TaxId,
                    Balance = customer.Balance,
                    CustomerStatusId = customer.CustomerStatusId,
                    PaysUnloading = customer.PaysUnloading,
                    AutoInvoice = customer.AutoInvoice,
                    InvoiceWithoutDocument = customer.InvoiceWithoutDocument,
                    ExtraInformation = customer.ExtraInformation,
                    //ContactOwnerId = customer.ContactOwnerId,
                    ParentAccountId = customer.ParentAccountId,
                    ImageUrl = customer.ImageUrl,
                    CreatedById = customer.CreatedById,
                    CreatedDate = customer.CreatedDate,
                    UpdatedById = customer.UpdatedById,
                    LastUpdatedOn = customer.LastUpdatedOn,

                    ContactInfoIds = [.. contacts
                        .Select(c => c.ContactInfoId)
                        .Distinct()],

                    CustomerContacts = contacts
                });
            }

            return result;
        }

        public async Task UpdateCustomerAsyncOLD(int customerId, UpdateCustomerDto customerDto)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId) ??
                           throw new Exception("Customer not found");

            customer.Name = customerDto.Name;

            //customer.Roles = [.. customerDto.Roles.Select(r => (CustomerRole)r)];
            await _customerCustomerRoleService.ReplaceCustomerRolesAsync(customerId, customerDto.RoleIds);

            customer.TaxId = customerDto.TaxId;
            customer.CustomerStatusId = customerDto.CustomerStatusId;
            customer.PaysUnloading = customerDto.PaysUnloading;
            customer.AutoInvoice = customerDto.AutoInvoice;
            customer.InvoiceWithoutDocument = customerDto.InvoiceWithoutDocument;
            customer.ExtraInformation = customerDto.ExtraInformation;
            //customer.CustomerContactId = customerDto.CustomerContactId;
            //customer.ContactOwnerId = customerDto.ContactOwnerId;
            customer.ParentAccountId = customerDto.ParentAccountId;
            //customer.ContactInfoId = customerDto.ContactInfoId;
            //customer.CustomerPO = customerDto.CustomerPO;
            customer.ImageUrl = customerDto.ImageUrl;

            customer.UpdatedById = customerDto.UpdatedById;

            //customer.Commission = customerDto.CommissionIds.Select(id => new Commission { CommissionId = id }).ToList();
            //customer.CustomerGroups = customerDto.CustomerGroupIds.Select(id => new CustomerGroup { GroupId = id }).ToList();
            //customer.Billings = customerDto.BillingIds.Select(id => new Billing { BillingId = id }).ToList();
            //customer.AllowedCurrencies = customerDto.AllowedCurrencyIds.Select(id => new AllowedCurrency { AllowedCurrencyId = id }).ToList();

            //SetUpdatedAudit(customer, customerDto.AuthorId);

            // Save basic fields first
            await _customerRepository.UpdateAsync(customer);

            // ================================
            // UPDATE RELATED ADDRESSES
            // ================================
            if (customerDto.AddressIds != null)
                foreach (var addressId in customerDto.AddressIds.Distinct())
                {
                    await _addressService.ValidateOwnershipAsync(addressId, OwnerType.Customer, customerId);
                    await _addressService.AssignToCustomerAsync(addressId, customerId);
                }

            // ================================
            // UPDATE RELATED EMAILS
            // ================================
            if (customerDto.EmailIds != null)
                foreach (var emailId in customerDto.EmailIds.Distinct())
                {
                    await _emailService.ValidateOwnershipAsync(emailId, OwnerType.Customer, customerId);
                    await _emailService.AssignToCustomerAsync(emailId, customerId);
                }

            // ================================
            // UPDATE RELATED PHONES
            // ================================
            if (customerDto.PhoneIds != null)
                foreach (var phoneId in customerDto.PhoneIds.Distinct())
                {
                    await _phoneService.ValidateOwnershipAsync(phoneId, OwnerType.Customer, customerId);
                    await _phoneService.AssignToCustomerAsync(phoneId, customerId);
                }
        }

        public async Task UpdateCustomerAsync(int customerId, UpdateCustomerDto dto)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId)
                ?? throw new Exception("Customer not found");

            customer.Name = dto.Name;
            customer.TaxId = dto.TaxId;
            customer.CustomerStatusId = dto.CustomerStatusId;
            customer.PaysUnloading = dto.PaysUnloading;
            customer.AutoInvoice = dto.AutoInvoice;
            customer.InvoiceWithoutDocument = dto.InvoiceWithoutDocument;
            customer.ExtraInformation = dto.ExtraInformation;
            customer.ParentAccountId = dto.ParentAccountId;
            customer.ImageUrl = dto.ImageUrl;
            customer.UpdatedById = dto.UpdatedById;

            await _customerRepository.UpdateCustomerWithRelationsAsync(
                customer,
                dto.ContactInfoIds,
                dto.AddressIds,
                dto.EmailIds,
                dto.PhoneIds,
                dto.RoleIds
            );
        }

        public async Task DeleteCustomerAsync(int customerId)
        {
            await _customerRepository.DeleteAsync(customerId);
        }

        public async Task<int> CreateCompleteCustomerAsync(CreateCompleteCustomerDto dto)
        {
            //var contactInfo = await _contactInfoService.GetContactInfoByIdAsync(dto.ContactInfoId)
            //    ?? throw new Exception("ContactInfo not found");

            //// Create CustomerContact
            //var customerContact = new CustomerContact
            //{
            //    Name = dto.CustomerContact.Name
            //    // ContactInfoId will be set in the repository
            //};

            if (dto.ContactInfoIds == null || dto.ContactInfoIds.Count == 0)
                throw new Exception("At least one contact info is required.");

            // Validate each ContactInfo exists
            foreach (var contactInfoId in dto.ContactInfoIds.Distinct())
                _ = await _contactInfoService.GetContactInfoByIdAsync(contactInfoId)
                    ?? throw new Exception($"ContactInfo {contactInfoId} not found");

            // ContactOwner: for now, just use the FIRST contactInfo as owner contact
            //var primaryContactInfoId = dto.ContactInfoIds.First();

            // Create ContactOwner
            //var contactOwner = new ContactOwner
            //{
            //    Name = dto.ContactOwner.Name,
            //    ContactInfoId = primaryContactInfoId
            //    // ContactInfoId will be set in the repository
            //};

            // Create Account and AccountDetail (if provided)
            Account account = null;
            if (dto.AccountDetail != null)
            {
                var accountDetail = new AccountDetail
                {
                    Type = dto.AccountDetail.Type,
                    Name = dto.AccountDetail.Name,
                    McNumber = dto.AccountDetail.McNumber,
                    DotNumber = dto.AccountDetail.DotNumber,
                    IsShareable = dto.AccountDetail.IsShareable
                };

                account = new Account
                {
                    Name = dto.Account?.Name ?? "Default Account",
                    Type = dto.Account?.Type ?? "System Defined",
                    AccountDetail = accountDetail
                };
            }

            // Create Customer
            var customer = new Customer
            {
                Name = dto.Name,
                TaxId = dto.TaxId,
                //ContactInfoId = contactInfo.ContactInfoId,
                CustomerStatusId = dto.CustomerStatusId,
                PaysUnloading = dto.PaysUnloading,
                AutoInvoice = dto.AutoInvoice,
                InvoiceWithoutDocument = dto.InvoiceWithoutDocument,
                ExtraInformation = dto.ExtraInformation,
                //CustomerPO = dto.CustomerPO,
                ImageUrl = dto.ImageUrl,
                CreatedById = dto.CreatedById,
                //Set in CreatedAudit method
                //CreatedDate = DateTime.UtcNow
                // Other relationships will be set in the repository
            };

            //SetCreatedAudit(customer, dto.AuthorId);

            // Delegate the entire transaction to the repository
            var customerId = await _customerRepository.AddCustomerWithRelatedEntitiesAsync(
                customer,
                dto.ContactInfoIds,
                account
            );
            //      contactOwner,        //customerContact,

            //
            // 5. CREATE NEW ADDRESSES (addressId = 0)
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

                    ContactInfoId = null,    // IMPORTANT!
                    CarrierId = null,    // IMPORTANT!
                    CustomerId = customerId
                };

                await _addressService.CreateAddressAsync(createDto);
            }

            //
            // 6. ASSIGN EXISTING ADDRESSES (addressId > 0)
            //
            foreach (var addressId in dto.AddressIds)
            {
                var address = await _addressService.GetAddressByIdAsync(addressId);

                if (address.ContactInfoId != null)
                    throw new Exception("Address belongs to ContactInfo, not Customer.");

                await _addressService.AssignToCustomerAsync(addressId, customerId);
            }

            //
            // 7. CREATE NEW EMAILS (emailId = 0)
            //
            foreach (var newEmail in dto.Emails.Where(e => e.EmailId == 0))
            {
                var createDto = new CreateEmailDto
                {
                    EmailAddress = newEmail.EmailAddress,
                    Type = newEmail.Type,
                    IsPrimary = newEmail.IsPrimary,

                    ContactInfoId = null,
                    CarrierId = null,
                    CustomerId = customerId
                };

                await _emailService.CreateEmailAsync(createDto);
            }

            //
            // 8. ASSIGN EXISTING EMAILS (emailId > 0)
            //
            foreach (var emailId in dto.EmailIds)
            {
                var email = await _emailService.GetEmailByIdAsync(emailId);

                if (email.ContactInfoId != null)
                    throw new Exception("Email belongs to ContactInfo.");

                await _emailService.AssignToCustomerAsync(emailId, customerId);
            }

            //
            // 9. CREATE NEW PHONES (phoneId = 0)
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
                    CarrierId = null,
                    CustomerId = customerId
                };

                await _phoneService.CreatePhoneAsync(createDto);
            }

            //
            // 10. ASSIGN EXISTING PHONES (phoneId > 0)
            //
            foreach (var phoneId in dto.PhoneIds)
            {
                var phone = await _phoneService.GetPhoneByIdAsync(phoneId);

                if (phone.ContactInfoId != null)
                    throw new Exception("Phone belongs to ContactInfo.");

                await _phoneService.AssignToCustomerAsync(phoneId, customerId);
            }

            // 11. Add roles
            if (dto.RoleIds != null && dto.RoleIds.Count > 0)
                await _customerCustomerRoleService.AddRolesToCustomerAsync(customerId, dto.RoleIds);

            return customerId;
        }
        //Related CI

        //Customer Credit
        public async Task<GetCustomerBalanceDto> GetBalanceAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId)
                ?? throw new Exception("Customer not found");

            return new GetCustomerBalanceDto
            {
                CustomerId = customer.CustomerId,
                Balance = customer.Balance ?? 0m
            };
        }

        public async Task<BalanceValidationResult> CanAffordAsync(
            int customerId,
            decimal amount)
        {
            if (amount < 0)
                throw new Exception("Amount cannot be negative.");

            var customer = await _customerRepository.GetByIdAsync(customerId)
                ?? throw new Exception("Customer not found");

            var balance = customer.Balance ?? 0m;

            //if (amount == 0)
            //{
            //    return new BalanceValidationResult
            //    {
            //        CanAfford = true,
            //        CurrentBalance = balance,
            //        RequiredAmount = 0,
            //        RemainingBalance = balance,
            //        Message = "No balance required."
            //    };
            //}

            var canAfford = balance >= amount;

            return new BalanceValidationResult
            {
                CanAfford = canAfford,
                CurrentBalance = balance,
                RequiredAmount = amount,
                RemainingBalance = balance - amount,
                Message = canAfford
                    ? "Sufficient balance."
                    : "Insufficient customer balance."
            };
        }

        public async Task ApplyCreditAsync(
            int customerId,
            decimal amount,
            int creditApplicationId)
        {
            if (amount <= 0)
                throw new Exception("Credit amount must be greater than zero.");

            var customer = await _customerRepository.GetByIdAsync(customerId)
                ?? throw new Exception("Customer not found");

            customer.Balance ??= 0m;
            customer.Balance += amount;

            customer.LastUpdatedOn = DateTime.UtcNow;

            await _customerRepository.UpdateAsync(customer);

            // FUTURE:
            // await _customerBalanceHistoryService.LogAsync(
            //     customerId,
            //     +amount,
            //     "Credit approved",
            //     creditApplicationId
            // );
        }

        public async Task DeductBalanceAsync(
            int customerId,
            decimal amount,
            int orderId)
        {
            if (amount <= 0)
                throw new Exception("Amount must be greater than zero.");

            var customer = await _customerRepository.GetByIdAsync(customerId)
                ?? throw new Exception("Customer not found");

            customer.Balance ??= 0m;

            if (customer.Balance < amount)
                throw new Exception("Insufficient balance.");

            customer.Balance -= amount;
            customer.LastUpdatedOn = DateTime.UtcNow;

            await _customerRepository.UpdateAsync(customer);

            // FUTURE:
            // await _customerBalanceHistoryService.LogAsync(
            //     customerId,
            //     -amount,
            //     "Order placed",
            //     orderId
            // );
        }

        public async Task RestoreBalanceAsync(
            int customerId,
            decimal amount,
            int orderId)
        {
            if (amount <= 0)
                throw new Exception("Amount must be greater than zero.");

            var customer = await _customerRepository.GetByIdAsync(customerId)
                ?? throw new Exception("Customer not found");

            customer.Balance ??= 0m;
            customer.Balance += amount;

            customer.LastUpdatedOn = DateTime.UtcNow;

            await _customerRepository.UpdateAsync(customer);

            // FUTURE:
            // await _customerBalanceHistoryService.LogAsync(
            //     customerId,
            //     +amount,
            //     "Order cancelled",
            //     orderId
            // );
        }

        public async Task SetBalanceAsync(
            int customerId,
            decimal newBalance,
            string reason)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId)
                ?? throw new Exception("Customer not found");

            if (string.IsNullOrWhiteSpace(reason))
                throw new Exception("Reason is required when setting balance.");

            customer.Balance = newBalance;
            customer.LastUpdatedOn = DateTime.UtcNow;

            await _customerRepository.UpdateAsync(customer);

            // FUTURE:
            // await _customerBalanceHistoryService.LogAsync(
            //     customerId,
            //     newBalance,
            //     $"Balance overridden: {reason}",
            //     null
            // );
        }
    }
}
//public async Task<int> CreateCustomerAsync(CreateCustomerDto customerDto)
//{
//    // Check for duplicates
//    if (await _customerRepository.Find(c => c.Name == customerDto.Name).AnyAsync())
//        throw new ArgumentException("Customer with the same name already exists.");
//    if (await _customerRepository.Find(c => c.TaxId == customerDto.TaxId).AnyAsync())
//        throw new ArgumentException("Customer with the same TaxId already exists.");
//    if (await _customerRepository.Find(c => c.CustomerPO == customerDto.CustomerPO).AnyAsync())
//        throw new ArgumentException("Customer with the same PO already exists.");

//    var customer = new Customer
//    {
//        Name = customerDto.Name,
//        TaxId = customerDto.TaxId,
//        CustomerStatusId = customerDto.CustomerStatusId,
//        PaysUnloading = customerDto.PaysUnloading,
//        AutoInvoice = customerDto.AutoInvoice,
//        InvoiceWithoutDocument = customerDto.InvoiceWithoutDocument,
//        SpecialInstructions = customerDto.SpecialInstructions,
//        CustomerContactId = customerDto.CustomerContactId,
//        ContactOwnerId = customerDto.ContactOwnerId,
//        ParentAccountId = customerDto.ParentAccountId,
//        ContactInfoId = customerDto.ContactInfoId,
//        CustomerPO = customerDto.CustomerPO,
//        ImageUrl = customerDto.ImageUrl
//        //Commission = customerDto.CommissionIds.Select(id => new Commission { CommissionId = id }).ToList(),
//        //CustomerGroups = customerDto.CustomerGroupIds.Select(id => new CustomerGroup { CustomerGroupId = id }).ToList(),
//        //Billings = customerDto.BillingIds.Select(id => new Billing { BillingId = id }).ToList(),
//        //AllowedCurrencies = customerDto.AllowedCurrencyIds.Select(id => new AllowedCurrency { AllowedCurrencyId = id }).ToList()
//    };

//    await _customerRepository.AddAsync(customer);

//    return customer.CustomerId;
//}
