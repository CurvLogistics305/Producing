import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";

export interface UpdateCustomerDto extends BaseEntityDto {
    name: string;

    roleIds: number[];

    taxId: string;
    customerStatusId: number;

    paysUnloading: boolean;
    autoInvoice: boolean;
    invoiceWithoutDocument: boolean;

    extraInformation?: string;

    parentAccountId?: number;

    imageUrl: string;

    /** multi-contact system */
    contactInfoIds: number[];

    addressIds: number[];
    emailIds: number[];
    phoneIds: number[];
}

// contactOwnerId: number;
// customerPO: string;
// commissionIds: number[];
// customerGroupIds: number[];
// billingIds: number[];
// allowedCurrencyIds: number[];