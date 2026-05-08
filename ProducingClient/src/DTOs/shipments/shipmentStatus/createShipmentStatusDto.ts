export interface CreateShipmentStatusDto {
    statusCode: string;
    notes: string;
    description: string;
    category: string;
    nextLocationType: string;
    globalLocationId: number;
    runningLateId: number;
}