export interface BillOfLadingTemplateDataDto {
    // Header
    shipDate: string;
    arrivalDate: string;
    invoiceNo: string;
    temp: string;
    terms: string;       // "Net 21"
    poNo: string;

    // Bill To / Ship To
    billTo: AddressBlockDto;
    shipTo: AddressBlockDto;

    // Comments
    comments: string;

    // Carrier Row
    carrierName: string;
    vehicleNo: string;
    trailerNo: string;
    freightBilling: string;
    freightRate: string;
    salesPerson: string;

    time: string;

    // Line Items
    items: BillOfLadingItemDto[];

    // Signatures
    driverName: string;
    driverSignature: string;
}

export interface AddressBlockDto {
    name: string;
    line1: string;
    line2: string;
    cityStateZip: string;
    phone: string;
}

export interface BillOfLadingItemDto {
    qty: number;
    description: string;
    uom: string;
    stCountry: string;
    label: string;
    pickupNumber: string;
    pallets: number;
    weight: number;
}