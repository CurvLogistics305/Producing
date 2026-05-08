export interface GetShipmentLocationTrackingDto {
    shipmentLocationTrackingId: number;
    providerName: string;
    latitude: number;
    longitude: number;
    trackingIdentifierType: string;
    trackingIdentifierValue: string;
    speed: number;
    speedUOM: string;
    odometer: number;
    odometerUOM: string;
    temperature: number;
    temperatureUOM: string;
    pingDateTime: Date;
}