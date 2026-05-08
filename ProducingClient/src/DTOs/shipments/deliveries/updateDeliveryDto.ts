export interface UpdateDeliveryDto {
    locationId?: number | null;
    plannedDateTime: Date;
    actualArrival: Date;
}