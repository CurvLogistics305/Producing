import { GetCarrierDto } from "src/DTOs/carriers/getCarrierDto";
import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";

export interface GetTransportationDto extends BaseEntityDto {
    transportationId: number;

    transportCode: string;

    carrierId?: number | null;
    carrier?: GetCarrierDto | null;
    carrierEmail: string;

    freightUOM: string;
    freightCost: number;
    freightPrice?: number | null;
    freightBilling: string;

    vehicleNumber: string;
    trailerNumber: string;
    invoiceNumber: string;

    accountingHold: boolean;
    hideCarrier: boolean;

    carrierName: string;
    freightMethod: string;
    recorderNumber: string;
    temperature?: string | null;
}
