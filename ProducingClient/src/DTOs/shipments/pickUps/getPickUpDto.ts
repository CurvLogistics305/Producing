export interface GetPickUpDto {
    pickUpId: number;
    locationId?: number | null;
    plannedDateTime: Date;
    actualArrival: Date;
}