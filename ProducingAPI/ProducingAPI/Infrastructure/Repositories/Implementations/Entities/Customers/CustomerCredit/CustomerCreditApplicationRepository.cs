using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CreditSupplierReference;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CustomerCreditStatus;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Document;
using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Extensions.Queryables;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers.CustomerCredit;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Customers.CustomerCredit
{
    public class CustomerCreditApplicationRepository(ApplicationDbContext context)
                : BaseRepository<CustomerCreditApplication>(context), ICustomerCreditApplicationRepository
    {
        public async Task<CustomerCreditApplication?> GetWithReferencesAsync(int id)
        {
            return await _context.CustomerCreditApplications
                .Include(ca => ca.Document)
                .Include(ca => ca.SupplierReferences)
                .Include(ca => ca.Customer)
                .FirstOrDefaultAsync(ca => ca.CustomerCreditApplicationId == id);
        }

        public async Task<PaginatedResult<GetCustomerCreditApplicationDto>> GetPagedAsync(
        CreditApplicationQueryParameters parameters)
        {
            var query = _context.CustomerCreditApplications
                .AsNoTracking()
                .Include(a => a.Customer)
                .Include(a => a.CustomerCreditStatus)
                .Include(a => a.Document)
                .Include(a => a.SupplierReferences)
                .AsQueryable();

            // ============= SEARCH ============
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.Trim().ToLower();

                query = query.Where(a =>
                    a.CompanyName.ToLower().Contains(term) ||
                    a.Customer.Name.ToLower().Contains(term) ||
                    a.EIN.ToLower().Contains(term) ||
                    a.InvoiceEmail.ToLower().Contains(term) ||
                    (a.CustomerCreditStatus != null && a.CustomerCreditStatus.Name.ToLower().Contains(term)) ||
                    (a.CreatedBy != null && (a.CreatedBy.FirstName + " " + a.CreatedBy.LastName).ToLower().Contains(term)) ||
                    (a.UpdatedBy != null && (a.UpdatedBy.FirstName + " " + a.UpdatedBy.LastName).ToLower().Contains(term))
                );
            }

            // ============= FILTERS ============
            if (parameters.CustomerId.HasValue)
                query = query.Where(a => a.CustomerId == parameters.CustomerId.Value);

            if (parameters.CreditStatusId.HasValue)
                query = query.Where(a => a.CustomerCreditStatusId == parameters.CreditStatusId.Value);

            if (parameters.ApplicationDateFrom.HasValue)
                query = query.Where(a => a.ApplicationDate >= parameters.ApplicationDateFrom.Value);

            if (parameters.ApplicationDateTo.HasValue)
                query = query.Where(a => a.ApplicationDate <= parameters.ApplicationDateTo.Value);

            // ============= SORT MAP ============
            var sortMap = new Dictionary<string, Expression<Func<CustomerCreditApplication, object>>>(
                StringComparer.OrdinalIgnoreCase)
            {
                ["ApplicationDate"] = a => a.ApplicationDate,
                ["CompanyName"] = a => a.CompanyName,
                ["CustomerName"] = a => a.Customer.Name,
                ["CreditStatusId"] = a => a.CustomerCreditStatusId ?? 0,
                ["CreatedDate"] = a => a.CreatedDate,
                ["LastUpdatedOn"] = a => a.LastUpdatedOn,
                ["CreatedBy"] = a => a.CreatedBy.LastName ?? string.Empty,
                ["UpdatedBy"] = a => a.UpdatedBy.LastName ?? string.Empty
            };

            // ============= PROJECTION ============
            Expression<Func<CustomerCreditApplication, GetCustomerCreditApplicationDto>> projection =
                a => new GetCustomerCreditApplicationDto
                {
                    CustomerCreditApplicationId = a.CustomerCreditApplicationId,

                    CustomerId = a.CustomerId,
                    Customer = a.Customer == null
                        ? null
                        : new GetCustomerDto
                        {
                            CustomerId = a.Customer.CustomerId,
                            Name = a.Customer.Name,
                            // add more if your GetCustomerDto has more
                        },

                    CustomerCreditStatusId = a.CustomerCreditStatusId,
                    CustomerCreditStatus = a.CustomerCreditStatus == null
                        ? null
                        : new GetCustomerCreditStatusDto
                        {
                            CustomerCreditStatusId = a.CustomerCreditStatus.CustomerCreditStatusId,
                            Name = a.CustomerCreditStatus.Name,
                            Description = a.CustomerCreditStatus.Description
                        },

                    DocumentId = a.DocumentId,
                    Document = a.Document == null
                        ? null
                        : new GetDocumentDto
                        {
        //public int DocumentId { get; set; }
        //public string Title { get; set; }
        //public int DocTypeId { get; set; }
        //public string UserId { get; set; }
        //public ICollection<Guid> FileIds { get; set; } // List of associated AppFile IDs

                            DocumentId = a.Document.DocumentId,
                            Title = a.Document.Title,
                            FileIds = a.Document.Files.Select(f => f.FileId).ToList()
                            // add more if your GetDocumentDto has more
                        },

                    ApplicationDate = a.ApplicationDate,
                    CompanyName = a.CompanyName,
                    BusinessAddress = a.BusinessAddress,
                    City = a.City,
                    State = a.State,
                    ZipCode = a.ZipCode,
                    PhoneNumber = a.PhoneNumber,
                    FaxNumber = a.FaxNumber,
                    EIN = a.EIN,
                    BusinessType = a.BusinessType,
                    ParentCompany = a.ParentCompany,
                    YearEstablished = a.YearEstablished,
                    TypeOfBusiness = a.TypeOfBusiness,
                    EstimatedMonthlyPurchases = a.EstimatedMonthlyPurchases,
                    CreditAmountRequested = a.CreditAmountRequested,
                    AccountsPayableContact = a.AccountsPayableContact,
                    InvoiceEmail = a.InvoiceEmail,

                    OwnerName = a.OwnerName,
                    Partner1Name = a.Partner1Name,
                    Partner2Name = a.Partner2Name,
                    President = a.President,
                    VicePresident = a.VicePresident,
                    Controller = a.Controller,
                    APSupervisor = a.APSupervisor,

                    BankName = a.BankName,
                    BankAddress = a.BankAddress,
                    BankCity = a.BankCity,
                    BankState = a.BankState,
                    BankPhone = a.BankPhone,
                    BankContactPerson = a.BankContactPerson,
                    BankAccountNumber = a.BankAccountNumber,

                    SupplierReferences = a.SupplierReferences
                        .Select(sr => new GetCreditSupplierReferenceDto
                        {
                            CreditSupplierReferenceId = sr.CreditSupplierReferenceId,
                            SupplierName = sr.SupplierName,
                            SupplierAddress = sr.SupplierAddress,
                            City = sr.City,
                            State = sr.State,
                            CustomerCreditApplicationId = sr.CustomerCreditApplicationId
                        })
                        .ToList(),

                    AgreedToTerms = a.AgreedToTerms,
                    AuthorizedName = a.AuthorizedName,
                    AuthorizedTitle = a.AuthorizedTitle,
                    AuthorizedSignature = a.AuthorizedSignature,

                    AchEnabled = a.AchEnabled,
                    AchContactName = a.AchContactName,
                    AchContactPhone = a.AchContactPhone,
                    AchContactFax = a.AchContactFax,
                    AchAccountType = a.AchAccountType,
                    AchBankName = a.AchBankName,
                    AchBankAddress = a.AchBankAddress,
                    AchRoutingNumber = a.AchRoutingNumber,
                    AchAccountNumber = a.AchAccountNumber,

                    CreatedDate = a.CreatedDate,
                    LastUpdatedOn = a.LastUpdatedOn,
                    CreatedById = a.CreatedById,
                    CreatedBy = a.CreatedBy == null ? null : new GetUserDto
                    {
                        UserId = a.CreatedBy.UserId,
                        FirstName = a.CreatedBy.FirstName,
                        LastName = a.CreatedBy.LastName,
                        Email = a.CreatedBy.Email,
                        Title = a.CreatedBy.Title,
                        AvatarUrl = a.CreatedBy.AvatarUrl
                    },
                    UpdatedById = a.UpdatedById,
                    UpdatedBy = a.UpdatedBy == null ? null : new GetUserDto
                    {
                        UserId = a.UpdatedBy.UserId,
                        FirstName = a.UpdatedBy.FirstName,
                        LastName = a.UpdatedBy.LastName,
                        Email = a.UpdatedBy.Email,
                        Title = a.UpdatedBy.Title,
                        AvatarUrl = a.UpdatedBy.AvatarUrl
                    }
                };

            // ============= PAGINATE ============
            return await query.PaginateAsync(
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize,
                sortBy: parameters.SortBy,
                sortDirection: parameters.SortDirection,
                sortSelectors: sortMap,
                projection: projection
            );
        }

        public async Task<CustomerCreditApplication> FindEntityByIdAsync(int id)
            => await _context.CustomerCreditApplications.FindAsync(id)
            ?? throw new Exception($"CustomerCreditApplication {id} not found.");
    }
}
