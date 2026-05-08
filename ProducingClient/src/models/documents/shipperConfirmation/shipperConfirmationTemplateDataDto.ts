export interface ShipperConfirmationTemplateDataDto {
    // Header
    shipDate: string;
    invoiceNumber: string;
    arrivalDate: string;
    fileNumber: string;
    terms: string;
    poNumber: string;

    // Parties
    vendorCustomerId: number;
    vendorName: string;
    vendorAddress: string;

    billToName: string;
    billToAddress: string;

    shipToName: string;
    shipToAddress: string;

    // Transportation
    carrier: string;
    vehicleNumber: string;
    trailerNumber: string;
    freightBilling: string;
    time: string;
    salesPerson: string;

    // Items
    items: ShipperConfirmationItemDto[];

    // Totals
    totalAmount: number;
}

export interface ShipperConfirmationItemDto {
    pickupNumber: string;
    quantity: number;
    description: string;
    label: string;
    problem: string;      // always empty for now
    contract: string;
    price: number;
    brkg: number | null;         // "Needs Source"
    extension: number;
}
