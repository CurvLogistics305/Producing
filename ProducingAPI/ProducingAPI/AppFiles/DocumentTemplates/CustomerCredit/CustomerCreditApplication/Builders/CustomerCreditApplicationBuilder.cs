using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditApplication.DTOs;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers.CustomerCredit;

namespace ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditApplication.Builders
{
    public interface ICustomerCreditApplicationBuilder
    {
        Task<CustomerCreditApplicationTemplateDataDto> BuildAsync(int customerCreditApplicationId);
    }

    public class CustomerCreditApplicationBuilder(ICustomerCreditApplicationService customerCreditApplicationService) : ICustomerCreditApplicationBuilder
    {
        private readonly ICustomerCreditApplicationService _customerCreditApplicationService = customerCreditApplicationService;

        public async Task<CustomerCreditApplicationTemplateDataDto> BuildAsync(int customerCreditApplicationId)
        {
            var application = await _customerCreditApplicationService.GetByIdAsync(customerCreditApplicationId);

            return new CustomerCreditApplicationTemplateDataDto
            {
                ApplicationDate = application.ApplicationDate,

                CompanyName = application.CompanyName,
                BusinessAddress = application.BusinessAddress,
                City = application.City,
                State = application.State,
                ZipCode = application.ZipCode,
                PhoneNumber = application.PhoneNumber,
                FaxNumber = application.FaxNumber,
                EIN = application.EIN,

                BusinessType = application.BusinessType,
                ParentCompany = application.ParentCompany,
                YearEstablished = application.YearEstablished,
                TypeOfBusiness = application.TypeOfBusiness,

                EstimatedMonthlyPurchases = application.EstimatedMonthlyPurchases,
                CreditAmountRequested = application.CreditAmountRequested,

                AccountsPayableContact = application.AccountsPayableContact,
                InvoiceEmail = application.InvoiceEmail,

                OwnerName = application.OwnerName,
                Partner1Name = application.Partner1Name,
                Partner2Name = application.Partner2Name,
                President = application.President,
                VicePresident = application.VicePresident,
                Controller = application.Controller,
                APSupervisor = application.APSupervisor,

                BankName = application.BankName,
                BankAddress = application.BankAddress,
                BankCity = application.BankCity,
                BankState = application.BankState,
                BankPhone = application.BankPhone,
                BankContactPerson = application.BankContactPerson,
                BankAccountNumber = application.BankAccountNumber,

                SupplierReferences = application.SupplierReferences,

                AuthorizedName = application.AuthorizedName,
                AuthorizedTitle = application.AuthorizedTitle,
                AuthorizedSignature = application.AuthorizedSignature
            };
        } 
    }
}
