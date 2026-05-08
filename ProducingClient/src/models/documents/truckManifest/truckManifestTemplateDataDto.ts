export interface TruckManifestTemplateDataDto {
    // Header
    shipDate: string;
    invoiceNumber: string;
    fileNumber: string;
    poNumber: string;
    arrivalDate: string;      // "Needs Source"
    recorder: string;
    temp: string;

    // Parties
    billTo: AddressBlockDto;
    shipTo: AddressBlockDto;

    // Carrier / summary row
    carrier: string;
    vehicleNumber: string;
    trailerNumber: string;
    freightBilling: string;
    freightRate: string;
    palletsSummary: string;   // "Needs Source"
    weightSummary: string;
    units: string;

    // Comments
    comments: string;

    // Line items
    items: TruckManifestItemDto[];
}

export interface TruckManifestItemDto {
    pickupNumber: string;
    vendor: string;
    quantity: number;
    description: string;

    wrhsPhone: string;     // "Needs Source"
    address: string;
    pallets: number;       // "Needs Source"
    weight: number;
}

export interface AddressBlockDto {
    name: string;
    line1: string;
    line2: string;
    cityStateZip: string;
}
