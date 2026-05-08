export interface CreateDestinationDto {
    name: string;
    location: string;
    timeZone: string;
    lastFreeDayId: number;
    shipmentDateId: number;
    addressId: number;
}