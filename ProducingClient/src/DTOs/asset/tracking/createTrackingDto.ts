export interface CreateTrackingDto {
    description: string;
    source: string;
    frequency: number;
    isTracking: boolean;
    isTrackable: boolean;
    deltaDistance: number;
    deltaTime: number;
    deviceCreatedOn: Date;

    // Related entities by their IDs
    addressId: number;
    routeStepId: number;
    lastEtaDetailId: number;
}