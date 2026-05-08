export interface GetGlobalRouteDto {
    globalRouteId: number;
    globalLocationId: number;
    appointmentNo: string;
    name: string;
    schedulingType: string;
    stopType: string;
    timezone: string;
    locode: string;
    segmentId: string;
    segmentSequence: number;
    sequence: number;
    state: string;
    appointmentId: number;
    shipmentAttributeId: number;
    expectedDwellTimeId: number;
    layoverTimeId: number;
    plannedDateId: number;
    originalAppointmentDateId: number;
    plannedAppointmentDateId: number;
    transportationId: number;
    fragmentDistanceId: number;
    stopLevelFragmentDistanceId: number;
    orders: number[];
    //customerOrders: number[];
    //carrierOrders: number[];
}
