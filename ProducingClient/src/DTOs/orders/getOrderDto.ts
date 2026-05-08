import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";
import { GetCarrierDto } from "../carriers/getCarrierDto";
import { GetCustomerDto } from "../customers/getCustomerDto";
import { GetNoteDto } from "../notes/getNoteDto";
import { GetOrderStatusDto } from "./orderStatus/getOrderStatusDto";
import { GetTransportationDto } from "../shipments/transportation/getTransportationDto";
import { GetPickUpDto } from "../shipments/pickUps/getPickUpDto";
import { GetDeliveryDto } from "../shipments/deliveries/getDeliveryDto";
import { GetLocationInfoDto } from "../locations/locationInfo/getLocationInfoDto";
import { GetOrderProductDto } from "./orderProduct/getOrderProductDto";
import { GetOrderShareDto } from "./orderShare/getOrderShareDto";

export interface GetOrderDto extends BaseEntityDto {
  orderId: number;

  legacyPO?: number | null;

  shipDate: Date;

  plannedShipDate: string;
  actualShipDate: string;

  plannedDeliveryDate: string;
  actualDeliveryDate: string;

  poNumber?: number;

  customerPONumber?: string | null;
  shipperPONumber?: string | null;

  // isParentOrder: boolean;
  // parentOrderId?: number | null;

  customId: string;
  // orderTypeId: number;

  orderStatusId: number;
  orderStatus: GetOrderStatusDto;

  paymentTerms: string;

  phase: string;
  lineItemNumberCounter: number;

  buyerCustomerId: number;
  buyerCustomer: GetCustomerDto;

  // shipperVendorCustomerId: number;
  // shipperVendorCustomer: GetCustomerDto;

  growerCustomerId: number;
  growerCustomer: GetCustomerDto;

  customerGlobalRouteId?: number;

  // carrierId: number;
  // carrier: GetCarrierDto;
  carrierId: number | null;
  carrier: GetCarrierDto | null;

  transportationId: number | null;
  transportation: GetTransportationDto | null;

  carrierGlobalRouteId?: number;

  invoiceDate?: Date;
  paymentDate?: Date;

  copyToCarrierOrder: boolean;

  //vendorId: number;
  //directionId: number;

  originId?: number; // LocationInfoId
  origin?: GetLocationInfoDto;

  destinationId?: number; // LocationInfoId
  destination?: GetLocationInfoDto | null;

  // startDate?: Date;
  // endDate?: Date;

  shipmentCount: number;

  pickUpId?: number;
  pickUp?: GetPickUpDto;

  deliveryId?: number;
  delivery?: GetDeliveryDto;

  totalMiles: number;
  totalCost?: number;
  // laneId: number;

  productIds: number[];
  costIds: number[];
  routeIds: number[];
  documentIds: number[];
  paymentIds: number[];
  invoiceIds: number[];
  deductionIds: number[];
  equipmentIds: number[];
  shipmentIds: number[];
  flexAttributeIds: number[];
  ltlShipmentServiceWrapperIds: number[];

  orderProducts?: GetOrderProductDto[];
  orderNotes?: GetNoteDto[];
  orderShares?: GetOrderShareDto[];

  // TBD
  // userGroupIds?: number[];
}