import { CreateTransportationDto } from "../shipments/transportation/createTransportationDto";
import { CreateOrderProductDto } from "./orderProduct/createOrderProductDto";

export interface UpdateCompleteOrderDto {

    updatedById: string;

    shipDate?: string | null;

    plannedShipDate?: string | null;
    actualShipDate?: string | null;

    plannedDeliveryDate?: string | null;
    actualDeliveryDate?: string | null;

    customerPONumber?: string | null;
    shipperPONumber?: string | null;

    paymentTerms?: string | null;
    phase?: string | null;

    buyerCustomerId: number;
    growerCustomerId?: number | null;

    carrierId?: number | null;

    transportation?: CreateTransportationDto | null;

    originId?: number | null;
    destinationId?: number | null;

    pickUpId?: number | null;
    deliveryId?: number | null;

    totalMiles?: number | null;

    orderProducts: CreateOrderProductDto[];
}