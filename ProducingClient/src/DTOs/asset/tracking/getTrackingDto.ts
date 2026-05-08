export interface GetTrackingDto {
    trackingId: number;
    description: string;
    source: string;
    frequency: number;
    isTracking: boolean;
    isTrackable: boolean;
    deltaDistance: number;
    deltaTime: number;
    createdOn: Date;
    deviceCreatedOn: Date;

    // Related entities by their IDs
    addressId: number;
    routeStepId: number;
    lastEtaDetailId: number;
}