import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";

export interface UpdateTransportationDto extends BaseEntityDto {
    transportCode?: string;

    carrierId?: number | null;
    carrierEmail?: string;

    freightUOM?: string;
    freightCost?: number;
    freightPrice?: number | null;
    freightBilling?: string;

    vehicleNumber?: string;
    trailerNumber?: string;
    invoiceNumber?: string;

    accountingHold?: boolean | null;
    hideCarrier?: boolean | null;

    carrierName?: string;
    freightMethod?: string;
    recorderNumber?: string;
    temperature?: string | null;
}
