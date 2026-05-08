import { CreateCreditSupplierReferenceDto } from "./creditSupplierReference/createCreditSupplierReferenceDto";

export interface CreateCustomerCreditApplicationDto {
    customerId: number;

    createdById: string;

    customerCreditStatusId?: number;

    documentId?: number; // optional for now

    // BUSINESS INFO
    applicationDate: Date;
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

    // OWNERS / OFFICERS
    ownerName: string;
    partner1Name?: string;
    partner2Name?: string;
    president?: string;
    vicePresident?: string;
    controller?: string;
    apSupervisor?: string;

    // BANK
    bankName: string;
    bankAddress: string;
    bankCity: string;
    bankState: string;
    bankPhone: string;
    bankContactPerson?: string;
    bankAccountNumber?: string;

    // Supplier references
    supplierReferences: CreateCreditSupplierReferenceDto[];

    // Terms
    agreedToTerms: boolean;

    // Signing
    authorizedName: string;
    authorizedTitle: string;
    authorizedSignature: string;

    // ACH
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