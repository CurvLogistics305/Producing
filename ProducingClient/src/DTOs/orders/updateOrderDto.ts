import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";
import { GetTransportationDto } from "../shipments/transportation/getTransportationDto";

export interface UpdateOrderDto {
    //AUTHOR
    updatedById: string;

    customId?: string;

    shipDate?: string;

    plannedShipDate?: string;
    actualShipDate?: string;

    plannedDeliveryDate?: string;
    actualDeliveryDate?: string;

    customerPONumber?: string | null;
    shipperPONumber?: string | null;

    orderStatusId?: number;

    paymentTerms: string;
    phase?: string;

    buyerCustomerId?: number;
    growerCustomerId?: number;

    carrierId?: number | null;

    // transportationId: number | null;
    // transportation: GetTransportationDto | null;

    originId?: number;
    destinationId?: number;

    pickUpId?: number;
    deliveryId?: number;

    totalMiles?: number;
}