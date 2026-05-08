export interface CreatePickUpDto {
    locationId?: number | null;
    plannedDateTime: Date;
    actualArrival: Date;
}