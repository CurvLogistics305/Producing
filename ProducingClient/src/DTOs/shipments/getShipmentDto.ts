export interface GetShipmentDto {
  shipmentId: number;
  customId: string;
  type: string;
  orderId: number;
  shipmentStatusId: number;
  // shipmentStatus: GetShipmentStatusDto;
  shipmentStartDateId: number;
  //  startDate: GetShipmentDateDto;
  shipmentEndDateId: number;
  // endDate: GetShipmentDateDto;
  ltlShipment: boolean;
  phase: string;
  marginId: number;
  details: string;
  origin: string;
  destination: string;
  transportationId: number;
  //  transportation: GetTransportationDto;
  trackingId: number;
  // tracking: GetTrackingDto;
  laneId: number;
  //  lane: GetLaneDto;

  globalRouteIds: number[];
  modeInfoIds: number[];
  groupIds: number[];
  equipmentIds: number[];
  contributorIds: number[];
}
