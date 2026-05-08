export interface DeliveryConfirmationTemplateDataDto {
    // Header
    shipDate: string;
    invoiceNo: string;       // Order.PONumber
    arrivalDate: string;
    fileNo: string;
    terms: string;
    poNumber: string;        // CustomerPONumber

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
    salesPerson: string;   // CreatedBy

    // Lines
    items: DeliveryConfirmationItemDto[];

    // Comments
    comments: string;

    // Footer / Meta
    printedDate: string;   // DateTime.Now
}

export interface DeliveryConfirmationItemDto {
    pickupNumber: string;
    vendor: string;
    quantity: number;
    description: string;
    stCountry: string;
    contract: string;
    fobPrice: number;
    brkg: number | null;
    freightRate: number | null;
    delPrice: number | null;
}
