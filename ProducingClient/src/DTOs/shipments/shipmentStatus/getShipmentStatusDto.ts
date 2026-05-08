export interface GetShipmentStatusDto {
    shipmentStatusId: number;
    statusCode: string;
    notes: string;
    description: string;
    category: string;
    nextLocationType: string;
    globalLocationId: number;
    runningLateId: number;
}