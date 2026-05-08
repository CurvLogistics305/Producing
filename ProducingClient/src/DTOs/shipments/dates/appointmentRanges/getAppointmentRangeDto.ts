import { GetShipmentDateDto } from "../shipmentDate/getShipmentStartDateDto";

export interface GetAppointmentRangeDto {
    appointmentRangeId: number;

    from: GetShipmentDateDto;
    to: GetShipmentDateDto;
}