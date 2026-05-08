import { GetDocumentDto } from "src/DTOs/document/getDocumentDto";
import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";
import { GetCreditSupplierReferenceDto } from "./creditSupplierReference/getCreditSupplierReferenceDto";
import { GetCustomerCreditStatusDto } from "./customerCreditStatus/getCustomerCreditStatusDto";
import { GetCustomerDto } from "../getCustomerDto";

export interface GetCustomerCreditApplicationDto extends BaseEntityDto {
    customerCreditApplicationId: number;

    customerCreditStatusId?: number;
    customerCreditStatus?: GetCustomerCreditStatusDto;

    customerId: number;
    customer?: GetCustomerDto;

    documentId?: number;
    document?: GetDocumentDto;

    // --- BUSINESS INFO ---
    applicationDate: string;
    companyName: string;
    businessAddress: string;
    city: string;
    state: string;
    zipCode: string;
    phoneNumber: string;
    faxNumber?: string;
    ein: string;

    businessType: string;
    parentCompany?: string;
    yearEstablished: number;
    typeOfBusiness: string;

    estimatedMonthlyPurchases: number;
    creditAmountRequested: number;

    accountsPayableContact: string;
    invoiceEmail: string;

    // --- OWNERS / OFFICERS ---
    ownerName: string;
    partner1Name?: string;
    partner2Name?: string;
    president?: string;
    vicePresident?: string;
    controller?: string;
    apSupervisor?: string;

    // --- BANK INFO ---
    bankName: string;
    bankAddress: string;
    bankCity: string;
    bankState: string;
    bankPhone: string;
    bankContactPerson?: string;
    bankAccountNumber?: string;

    // --- SUPPLIER REFERENCES ---
    supplierReferences: GetCreditSupplierReferenceDto[];

    // --- CREDIT TERMS ACKNOWLEDGMENT ---
    agreedToTerms: boolean;

    // --- AUTHORIZED SIGNATURE ---
    authorizedName: string;
    authorizedTitle: string;
    authorizedSignature: string;

    // --- ACH ---
    achEnabled: boolean;
    achContactName?: string;
    achContactPhone?: string;
    achContactFax?: string;

    achAccountType?: string;
    achBankName?: string;
    achBankAddress?: string;
    achRoutingNumber?: string;
    achAccountNumber?: string;
}