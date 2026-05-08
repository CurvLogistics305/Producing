using ProducingAPI.Core.Domain.DTOs.Entities.Customer;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CreditSupplierReference;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CustomerCreditStatus;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Document;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers.CustomerCredit;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Customers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Documents;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers.CustomerCredit;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Customers.CustomerCredit
{
    public class CustomerCreditApplicationService(
        ICustomerCreditApplicationRepository customerCreditApplicationRepository,
        ICustomerCreditStatusService customerCreditStatusService,
        ICreditSupplierReferenceService creditSupplierReferenceService,
        ICustomerService customerService,
        IDocumentService documentService) : ICustomerCreditApplicationService
    {
        private readonly ICustomerCreditApplicationRepository _customerCreditApplicationRepository = customerCreditApplicationRepository;
        private readonly ICustomerCreditStatusService _customerCreditStatusService = customerCreditStatusService;
        private readonly ICreditSupplierReferenceService _creditSupplierReferenceService = creditSupplierReferenceService;
        private readonly ICustomerService _customerService = customerService;
        private readonly IDocumentService _documentService = documentService;

        public Task<PaginatedResult<GetCustomerCreditApplicationDto>> GetPagedAsync(
            CreditApplicationQueryParameters parameters)
            => _customerCreditApplicationRepository.GetPagedAsync(parameters);

        // --------------------------------------------------
        // GET BY ID
        // --------------------------------------------------
        public async Task<GetCustomerCreditApplicationDto> GetByIdAsync(int id)
        {
            var entity = await _customerCreditApplicationRepository.GetWithReferencesAsync(id)
                         ?? throw new Exception("Credit Application not found");

            return MapToGetDto(entity);
        }

        // --------------------------------------------------
        // CREATE
        // --------------------------------------------------
        public async Task<int> CreateAsync(CreateCustomerCreditApplicationDto dto)
        {
            // Validate customer exists
            _ = await _customerService.GetCustomerByIdAsync(dto.CustomerId)
                ?? throw new Exception("Customer not found");

            // Validate document if provided
            if (dto.DocumentId.HasValue)
            {
                _ = await _documentService.GetDocumentByIdAsync(dto.DocumentId.Value)
                    ?? throw new Exception("Document not found");
            }

            var entity = MapToEntity(dto);

            if (!dto.CustomerCreditStatusId.HasValue)
                entity.CustomerCreditStatusId = 1;  // Pending
            else
            {
                _ = await _customerCreditStatusService.GetByIdAsync(dto.CustomerCreditStatusId.Value)
                    ?? throw new Exception("Invalid credit status");

                entity.CustomerCreditStatusId = dto.CustomerCreditStatusId.Value;
            }

            await _customerCreditApplicationRepository.AddAsync(entity);

            // Save supplier references
            foreach (var srDto in dto.SupplierReferences)
            {
                var reference = new CreateCreditSupplierReferenceDto
                {
                    SupplierName = srDto.SupplierName,
                    SupplierAddress = srDto.SupplierAddress,
                    City = srDto.City,
                    State = srDto.State,
                    CustomerCreditApplicationId = entity.CustomerCreditApplicationId
                };

                await _creditSupplierReferenceService.CreateAsync(reference);
            }

            return entity.CustomerCreditApplicationId;
        }

        // --------------------------------------------------
        // UPDATE
        // --------------------------------------------------
        public async Task UpdateAsync(int id, UpdateCustomerCreditApplicationDto dto)
        {
            var entity = await _customerCreditApplicationRepository.GetWithReferencesAsync(id)
                         ?? throw new Exception("Credit Application not found");

            // Basic validation
            if (dto.DocumentId.HasValue)
            {
                _ = await _documentService.GetDocumentByIdAsync(dto.DocumentId.Value)
                    ?? throw new Exception("Document not found");
            }

            ApplyUpdates(entity, dto);

            await _customerCreditApplicationRepository.UpdateAsync(entity);

            // Replace all supplier references
            await ReplaceSupplierReferences(entity.CustomerCreditApplicationId, dto.SupplierReferences);
        }

        //public async Task UpdateStatusAsync(int id, int statusId)
        //{
        //    var app = await _customerCreditApplicationRepository.GetByIdAsync(id)
        //        ?? throw new Exception("Credit application not found");

        //    app.CustomerCreditStatusId = statusId;
        //    app.LastUpdatedOn = DateTime.UtcNow;

        //    await _customerCreditApplicationRepository.UpdateAsync(app);
        //}
        public async Task UpdateStatusAsync(int id, int newStatusId)
        {
            //Fetch with related data for business logic
            var app = await _customerCreditApplicationRepository
                .GetWithReferencesAsync(id)
                ?? throw new Exception("Credit application not found");

            var oldStatusId = app.CustomerCreditStatusId;

            // No-op protection, dont repeat status change and apply credit mutation
            if (oldStatusId == newStatusId)
                return;

            // Apply new status
            app.CustomerCreditStatusId = newStatusId;
            app.LastUpdatedOn = DateTime.UtcNow;

            // -------- BUSINESS TRANSITIONS --------

            // PENDING -> APPROVED (1 for Pending, 2 for Approved)
            if (oldStatusId == 1 && newStatusId == 2)
            {
                if (app.CreditAmountRequested <= 0)
                    throw new Exception("Approved credit amount must be greater than zero.");

                await _customerService.ApplyCreditAsync(
                    app.CustomerId,
                    app.CreditAmountRequested,
                    app.CustomerCreditApplicationId
                );
            }

            // APPROVED -> REJECTED (no rollback for now)
            if (oldStatusId == 2 && newStatusId == 3)
            {
                // Explicitly do nothing
                // (future: optional balance rollback if business wants)
            }

            // REJECTED -> APPROVED (blocked) -> NOTE: Reconfigure to send alert in UI
            if (oldStatusId == 3 && newStatusId == 2)
                throw new Exception(
                    "Rejected applications cannot be approved. A new credit application is required."
                );
            
            await _customerCreditApplicationRepository.UpdateAsync(app);
        }

        private async Task ReplaceSupplierReferences(
            int creditId,
            IEnumerable<CreateCreditSupplierReferenceDto> newList)
        {
            var existing = await _creditSupplierReferenceService.FindAsync(sr => sr.CustomerCreditApplicationId == creditId);

            foreach (var e in existing)
                await _creditSupplierReferenceService.DeleteAsync(e.CreditSupplierReferenceId);

            foreach (var srDto in newList)
            {
                await _creditSupplierReferenceService.CreateAsync(new CreateCreditSupplierReferenceDto
                {
                    SupplierName = srDto.SupplierName,
                    SupplierAddress = srDto.SupplierAddress,
                    City = srDto.City,
                    State = srDto.State,
                    CustomerCreditApplicationId = creditId
                });
            }
        }

        // --------------------------------------------------
        // DELETE
        // --------------------------------------------------
        public async Task DeleteAsync(int id)
        {
            _ = await _customerCreditApplicationRepository.GetByIdAsync(id)
                         ?? throw new Exception("Credit Application not found");

            await _customerCreditApplicationRepository.DeleteAsync(id);
        }

        // --------------------------------------------------
        // Mapping helpers
        // --------------------------------------------------

        private CustomerCreditApplication MapToEntity(CreateCustomerCreditApplicationDto dto)
        {
            return new CustomerCreditApplication
            {
                CustomerId = dto.CustomerId,

                CreatedById = dto.CreatedById,

                //Handled in referenced method
                //CustomerCreditStatusId = dto.CustomerCreditStatusId,
                DocumentId = dto.DocumentId,

                ApplicationDate = dto.ApplicationDate,
                CompanyName = dto.CompanyName,
                BusinessAddress = dto.BusinessAddress,
                City = dto.City,
                State = dto.State,
                ZipCode = dto.ZipCode,
                PhoneNumber = dto.PhoneNumber,
                FaxNumber = dto.FaxNumber,
                EIN = dto.EIN,

                BusinessType = dto.BusinessType,
                ParentCompany = dto.ParentCompany,
                YearEstablished = dto.YearEstablished,
                TypeOfBusiness = dto.TypeOfBusiness,

                EstimatedMonthlyPurchases = dto.EstimatedMonthlyPurchases,
                CreditAmountRequested = dto.CreditAmountRequested,

                AccountsPayableContact = dto.AccountsPayableContact,
                InvoiceEmail = dto.InvoiceEmail,

                OwnerName = dto.OwnerName,
                Partner1Name = dto.Partner1Name,
                Partner2Name = dto.Partner2Name,
                President = dto.President,
                VicePresident = dto.VicePresident,
                Controller = dto.Controller,
                APSupervisor = dto.APSupervisor,

                BankName = dto.BankName,
                BankAddress = dto.BankAddress,
                BankCity = dto.BankCity,
                BankState = dto.BankState,
                BankPhone = dto.BankPhone,
                BankContactPerson = dto.BankContactPerson,
                BankAccountNumber = dto.BankAccountNumber,

                AgreedToTerms = dto.AgreedToTerms,

                AuthorizedName = dto.AuthorizedName,
                AuthorizedTitle = dto.AuthorizedTitle,
                AuthorizedSignature = dto.AuthorizedSignature,

                AchEnabled = dto.AchEnabled,
                AchContactName = dto.AchContactName,
                AchContactPhone = dto.AchContactPhone,
                AchContactFax = dto.AchContactFax,
                AchAccountType = dto.AchAccountType,
                AchBankName = dto.AchBankName,
                AchBankAddress = dto.AchBankAddress,
                AchRoutingNumber = dto.AchRoutingNumber,
                AchAccountNumber = dto.AchAccountNumber
            };
        }

        private GetCustomerCreditApplicationDto MapToGetDto(CustomerCreditApplication entity)
        {
            return new GetCustomerCreditApplicationDto
            {
                CustomerCreditApplicationId = entity.CustomerCreditApplicationId,

                CustomerCreditStatusId = entity.CustomerCreditStatusId,
                CustomerCreditStatus = entity.CustomerCreditStatus == null ? null : new GetCustomerCreditStatusDto
                {
                    CustomerCreditStatusId = entity.CustomerCreditStatus.CustomerCreditStatusId,
                    Name = entity.CustomerCreditStatus.Name,
                    Description = entity.CustomerCreditStatus.Description
                },

                CustomerId = entity.CustomerId,
                Customer = entity.Customer == null ? null : new GetCustomerDto
                {
                    Name = entity.Customer.Name
                },

                DocumentId = entity.DocumentId,

                // Optional Document
                Document = entity.Document == null ? null : new GetDocumentDto
                {
                    DocumentId = entity.Document.DocumentId,
                    Title = entity.Document.Title,
                    DocTypeId = entity.Document.DocTypeId,
                    CreatedById = entity.Document.CreatedById,
                    FileIds = entity.Document.Files?.Select(f => f.FileId).ToList()
                },

                ApplicationDate = entity.ApplicationDate,
                CompanyName = entity.CompanyName,
                BusinessAddress = entity.BusinessAddress,
                City = entity.City,
                State = entity.State,
                ZipCode = entity.ZipCode,
                PhoneNumber = entity.PhoneNumber,
                FaxNumber = entity.FaxNumber,
                EIN = entity.EIN,

                BusinessType = entity.BusinessType,
                ParentCompany = entity.ParentCompany,
                YearEstablished = entity.YearEstablished,
                TypeOfBusiness = entity.TypeOfBusiness,

                EstimatedMonthlyPurchases = entity.EstimatedMonthlyPurchases,
                CreditAmountRequested = entity.CreditAmountRequested,

                AccountsPayableContact = entity.AccountsPayableContact,
                InvoiceEmail = entity.InvoiceEmail,

                OwnerName = entity.OwnerName,
                Partner1Name = entity.Partner1Name,
                Partner2Name = entity.Partner2Name,
                President = entity.President,
                VicePresident = entity.VicePresident,
                Controller = entity.Controller,
                APSupervisor = entity.APSupervisor,

                BankName = entity.BankName,
                BankAddress = entity.BankAddress,
                BankCity = entity.BankCity,
                BankState = entity.BankState,
                BankPhone = entity.BankPhone,
                BankContactPerson = entity.BankContactPerson,
                BankAccountNumber = entity.BankAccountNumber,

                SupplierReferences = [.. entity.SupplierReferences
                    .Select(sr => new GetCreditSupplierReferenceDto
                    {
                        CreditSupplierReferenceId = sr.CreditSupplierReferenceId,
                        SupplierName = sr.SupplierName,
                        SupplierAddress = sr.SupplierAddress,
                        City = sr.City,
                        State = sr.State,
                        CustomerCreditApplicationId = entity.CustomerCreditApplicationId
                    })],

                AgreedToTerms = entity.AgreedToTerms,

                AuthorizedName = entity.AuthorizedName,
                AuthorizedTitle = entity.AuthorizedTitle,
                AuthorizedSignature = entity.AuthorizedSignature,

                AchEnabled = entity.AchEnabled,
                AchContactName = entity.AchContactName,
                AchContactPhone = entity.AchContactPhone,
                AchContactFax = entity.AchContactFax,
                AchAccountType = entity.AchAccountType,
                AchBankName = entity.AchBankName,
                AchBankAddress = entity.AchBankAddress,
                AchRoutingNumber = entity.AchRoutingNumber,
                AchAccountNumber = entity.AchAccountNumber,

                // Base fields
                CreatedById = entity.CreatedById,
                UpdatedById = entity.UpdatedById,
                CreatedDate = entity.CreatedDate,
                LastUpdatedOn = entity.LastUpdatedOn
            };
        }

        private void ApplyUpdates(CustomerCreditApplication entity, UpdateCustomerCreditApplicationDto dto)
        {
            entity.CustomerCreditStatusId = dto.CustomerCreditStatusId;
            // Optional Document update
            entity.DocumentId = dto.DocumentId;

            // --- BUSINESS INFO ---
            entity.ApplicationDate = dto.ApplicationDate;
            entity.CompanyName = dto.CompanyName;
            entity.BusinessAddress = dto.BusinessAddress;
            entity.City = dto.City;
            entity.State = dto.State;
            entity.ZipCode = dto.ZipCode;
            entity.PhoneNumber = dto.PhoneNumber;
            entity.FaxNumber = dto.FaxNumber;
            entity.EIN = dto.EIN;

            entity.BusinessType = dto.BusinessType;
            entity.ParentCompany = dto.ParentCompany;
            entity.YearEstablished = dto.YearEstablished;
            entity.TypeOfBusiness = dto.TypeOfBusiness;

            entity.EstimatedMonthlyPurchases = dto.EstimatedMonthlyPurchases;
            entity.CreditAmountRequested = dto.CreditAmountRequested;

            entity.AccountsPayableContact = dto.AccountsPayableContact;
            entity.InvoiceEmail = dto.InvoiceEmail;

            // --- OWNERS / OFFICERS ---
            entity.OwnerName = dto.OwnerName;
            entity.Partner1Name = dto.Partner1Name;
            entity.Partner2Name = dto.Partner2Name;
            entity.President = dto.President;
            entity.VicePresident = dto.VicePresident;
            entity.Controller = dto.Controller;
            entity.APSupervisor = dto.APSupervisor;

            // --- BANK INFO ---
            entity.BankName = dto.BankName;
            entity.BankAddress = dto.BankAddress;
            entity.BankCity = dto.BankCity;
            entity.BankState = dto.BankState;
            entity.BankPhone = dto.BankPhone;
            entity.BankContactPerson = dto.BankContactPerson;
            entity.BankAccountNumber = dto.BankAccountNumber;

            // --- TERMS ---
            entity.AgreedToTerms = dto.AgreedToTerms;

            // --- AUTH SIGNATURE ---
            entity.AuthorizedName = dto.AuthorizedName;
            entity.AuthorizedTitle = dto.AuthorizedTitle;
            entity.AuthorizedSignature = dto.AuthorizedSignature;

            // --- ACH ---
            entity.AchEnabled = dto.AchEnabled;
            entity.AchContactName = dto.AchContactName;
            entity.AchContactPhone = dto.AchContactPhone;
            entity.AchContactFax = dto.AchContactFax;

            entity.AchAccountType = dto.AchAccountType;
            entity.AchBankName = dto.AchBankName;
            entity.AchBankAddress = dto.AchBankAddress;
            entity.AchRoutingNumber = dto.AchRoutingNumber;
            entity.AchAccountNumber = dto.AchAccountNumber;
        }
    }
}
