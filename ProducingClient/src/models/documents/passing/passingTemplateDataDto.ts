export interface PassingTemplateDataDto {
    invoiceNumber?: string | null;
    fileNumber?: string | null;
    poNumber?: string | null;
    terms?: string | null;
    shipDate?: string | null;
    arrivalDate?: string | null;

    billToName?: string | null;
    billToAddress?: string | null;
    shipToName?: string | null;
    shipToAddress?: string | null;

    carrier?: string | null;
    vehicleNumber?: string | null;
    trailerNumber?: string | null;
    freightBilling?: string | null;
    freightRate?: string | null;
    time?: string | null;
    salesPerson?: string | null;

    items: PassingItemDto[];
    comments?: string | null;
}

export interface PassingItemDto {
    refNumber?: string | null;
    description?: string | null;
    label?: string | null;
    contract?: string | null;
    stCountry?: string | null;   // note: matches STCountry but camelCased
    quantity: number;
    unitPrice: number;
    extension: number;
}
