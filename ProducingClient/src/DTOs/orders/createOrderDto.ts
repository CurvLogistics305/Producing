import { CreateTransportationDto } from "../shipments/transportation/createTransportationDto";

export interface CreateOrderDto {
    legacyPo?: number | null;

    //ShipDate is date in the system, but due to the datetime picker in the UI, we use nullable string to default to DateTime.Now
    // shipDate?: Date;
    shipDate: string;

    plannedShipDate: string;
    // actualShipDate: string;

    plannedDeliveryDate: string;
    // actualDeliveryDate: string;

    poNumber?: number;
    //customId: string;

    customerPoNumber?: string | null;
    shipperPoNumber?: string | null;

    // isParentOrder: boolean;
    // parentOrderId?: number | null;

    // orderTypeId: number | null;
    orderStatusId: number | null;
    paymentTerms: string;
    phase: string;
    lineItemNumberCounter: number;

    createdById: string; // UserId for creation

    buyerCustomerId: number | null;
    // shipperVendorCustomerId: number | null;
    growerCustomerId: number | null;

    customerGlobalRouteId?: number;

    carrierId: number | null;
    carrierGlobalRouteId?: number;

    invoiceDate?: Date;
    paymentDate?: Date;

    copyToCarrierOrder: boolean;

    //vendorId: number;
    //directionId: number;

    originId?: number; // LocationInfoId
    destinationId?: number; // LocationInfoId

    // startDate?: Date;
    // endDate?: Date;

    shipmentCount: number;

    pickUpId?: number;
    deliveryId?: number;

    totalMiles: number;
    // laneId: number;

    // Optionally include these fields in the future if needed
    // Dedicated to the junction table services to create 1 OrderId -> N
    productIds: number[];
    costIds?: number[];
    routeIds?: number[];
    documentIds?: number[];
}