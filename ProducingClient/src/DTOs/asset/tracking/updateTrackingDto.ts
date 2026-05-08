export interface UpdateTrackingDto {
    description: string;
    source: string;
    frequency: number;
    isTracking: boolean;
    isTrackable: boolean;
    deltaDistance: number;
    deltaTime: number;

    // Related entities by their IDs (can be updated)
    addressId: number;
    routeStepId: number;
    lastEtaDetailId: number;
}