export interface CreateDeliveryDto {
    locationId?: number | null;
    plannedDateTime: Date;
    actualArrival: Date;
}