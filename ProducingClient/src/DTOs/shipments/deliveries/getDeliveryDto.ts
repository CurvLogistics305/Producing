export interface GetDeliveryDto {
    deliveryId: number;
    locationId?: number | null;
    plannedDateTime: Date;
    actualArrival: Date;
}