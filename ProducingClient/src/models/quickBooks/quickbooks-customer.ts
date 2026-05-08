import { QuickBooksAddress } from "./quickbooks-address";

export interface QuickBooksCustomer {
    id: string;
    syncToken: string;
    displayName: string;
    givenName: string;
    familyName: string;
    companyName: string;
    taxable: boolean;
    taxExemptionId: string;
    taxId: string;
    email: string;
    mobile: string;
    address: QuickBooksAddress;
}
