export interface CreateTransportationDto {
    // OPTIONAL
    transportCode?: string;

    carrierId?: number | null;
    carrierEmail?: string;

    // REQUIRED (business)
    freightUOM: string;
    freightCost: number;
    freightPrice: number;
    freightBilling: string;

    vehicleNumber?: string;
    trailerNumber?: string;
    invoiceNumber?: string;

    accountingHold?: boolean;
    hideCarrier?: boolean;

    carrierName?: string;
    freightMethod?: string;
    recorderNumber?: string;
    temperature?: string | null;
}
// set automatically during CreateCompleteOrder
// orderId?: number | null;
