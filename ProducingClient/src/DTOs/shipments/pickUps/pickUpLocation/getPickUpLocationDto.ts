export interface GetPickUpLocationDto {
    pickUpLocationId: number;
    globalShipLocationId: number;
    name: string;

    locationId: number;
    productPickUpLocationIds: number[];
    // location: GetLocationDto;
    // productPickUpLocationsDto: GetProductPickUpLocationDto[];
}
