export interface InvoiceTemplateDataDto {
    // Header
    invoiceNumber: string;
    fileNumber: string;
    poNumber: string;
    terms: string;
    shipDate: string;
    arrivalDate: string;

    // Parties
    billToName: string;
    billToAddress: string;
    shipToName: string;
    shipToAddress: string;

    // Transport / Logistics
    carrier: string;
    vehicleNumber: string;
    trailerNumber: string;
    freightBilling: string;
    freightRate: string;
    time: string;
    salesPerson: string;

    // Body
    items: InvoiceItemDto[];

    // Footer
    comments: string;
    legalNotes: string;

    // Totals
    totalDue: number;
}

export interface InvoiceItemDto {
    refNumber: string;
    quantity: number;
    description: string;
    stCountry: string;
    label: string;
    contract: string;
    unitPrice: number;
    extension: number;
}
