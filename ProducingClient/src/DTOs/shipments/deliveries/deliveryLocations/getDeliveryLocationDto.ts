export interface GetDeliveryLocationDto {
    deliveryLocationId: number;
    globalShipLocationId: number;
    name: string;
    locationId: number;
    productDeliveryLocationIds: number[];
}