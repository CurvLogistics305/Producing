export interface CreateCustomerDto {
    name: string;
    roles: number[];
    taxId: string;
    customerStatusId: number;
    paysUnloading: boolean;
    autoInvoice: boolean;
    invoiceWithoutDocument: boolean;
    extraInformation?: string;

    customerContactId: number;
    // contactOwnerId: number;

    parentAccountId?: number; // Optional

    // customerPO: string;
    imageUrl: string;

    contactInfoIds: number[];

    // commissionIds: number[];
    // customerGroupIds: number[];
    // billingIds: number[];
    // allowedCurrencyIds: number[];
}
