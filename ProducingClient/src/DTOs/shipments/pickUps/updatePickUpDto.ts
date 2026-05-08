export interface UpdatePickUpDto {
    locationId?: number | null;
    plannedDateTime: Date;
    actualArrival: Date;
}