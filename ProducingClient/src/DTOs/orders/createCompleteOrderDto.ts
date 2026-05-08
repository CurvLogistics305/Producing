import { CreateNoteDto } from "../notes/createNoteDto";
import { CreatePaymentDto } from "../payments/createPaymentDto";
import { CreateDeductionDto } from "../payments/deduction/createDeductionDto";
import { CreateInvoiceDto } from "../payments/invoice/createInvoiceDto";
import { CreateTransportationDto } from "../shipments/transportation/createTransportationDto";
import { CreateFlexAttributeDto } from "./flexAttribue/createFlexAttributeDto";
import { CreateLtlShipmentServiceWrapperDto } from "./ltlShipmentServiceWrapper/createLtlShipmentServiceWrapperDto";
import { CreateOrderCostDto } from "./orderCost/createOrderCostDto";
import { CreateOrderDocumentDto } from "./orderDocument/createOrderDocumentDto";
import { CreateOrderProductDto } from "./orderProduct/createOrderProductDto";
import { CreateOrderRouteDto } from "./orderRoute/createOrderRouteDto";
import { CreateOrderShipmentDto } from "./orderShipment/createOrderShipmentDto";

export interface CreateCompleteOrderDto {
    legacyPo?: number | null;

    // shipDate: Date;
    shipDate: string;

    plannedShipDate: string;
    // actualShipDate: string;

    plannedDeliveryDate: string;
    // actualDeliveryDate: string;

    poNumber?: number;
    // Basic Order Info
    // isParentOrder: boolean;
    // parentOrderId?: number | null;

    customerPoNumber?: string | null;
    shipperPoNumber?: string | null;

    // orderTypeId: number | null;
    orderStatusId: number | null;

    paymentTerms: string;

    phase: string;
    lineItemNumberCounter: number;

    createdById: string;

    // Customer & Carrier

    buyerCustomerId: number | null;
    // shipperVendorCustomerId: number | null;
    growerCustomerId: number | null;

    customerGlobalRouteId?: number | null;

    carrierId: number | null;

    transportation?: CreateTransportationDto | null;

    carrierGlobalRouteId?: number | null;

    // Vendor & Direction
    //vendorId: number;
    //directionId: number;

    // Timing
    invoiceDate?: Date | null;
    paymentDate?: Date | null;
    // startDate?: Date | null;
    // endDate?: Date | null;

    // Locations
    originId?: number;
    destinationId?: number;

    // Pickup & Delivery
    pickUpId?: number;
    deliveryId?: number;

    // Optional Meta
    copyToCarrierOrder: boolean;
    shipmentCount: number;
    totalMiles: number;
    // laneId: number;

    // Collections (Associated)
    orderProducts?: CreateOrderProductDto[];
    orderDocuments?: CreateOrderDocumentDto[];
    orderCosts?: CreateOrderCostDto[];
    orderRoutes?: CreateOrderRouteDto[];
    documentIds?: number[];
    equipmentIds?: number[];
    orderShipments?: CreateOrderShipmentDto[];
    flexAttributes?: CreateFlexAttributeDto[];

    // Optional for later
    payments?: CreatePaymentDto[];
    invoices?: CreateInvoiceDto[];
    deductions?: CreateDeductionDto[];
    ltlShipmentServiceWrappers?: CreateLtlShipmentServiceWrapperDto[];
    notes?: CreateNoteDto[];
}
