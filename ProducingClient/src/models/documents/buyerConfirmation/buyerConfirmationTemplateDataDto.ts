export interface BuyerConfirmationTemplateDataDto {
    shipDate: string;
    invoiceNumber: string;
    arrivalDate: string;
    fileNumber: string;
    terms: string;
    poNumber: string;

    billTo: string;
    shipTo: string;
    comments: string;

    // Transportation
    carrier: string;
    vehicleNumber: string;
    trailerNumber: string;
    freightBilling: string;
    freightRate: string;
    time: string;
    salesPerson: string;

    items: BuyerConfirmationItemDto[];
}

export interface BuyerConfirmationItemDto {
    pickupNumber: string;
    vendor: string;
    quantity: number;
    description: string;
    stCountry: string;
    label: string;
    contract: string;
    price: number;
    brkg: string;
}
