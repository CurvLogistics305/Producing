export interface GetModeInfoDto {
    modeInfoId: number;
    segmentId: string;
    containerNumber: string;
    bookingNumber: string;
    mode: string;
    serviceType: string;
    masterBillOfLading: string;
    totalLinearFeet: number;
    steamShipLineId: number;
    integrationMetadataId: number;
    paymentTermId: number;
    totalSegmentValue: number;
    //NOTE: QETU KA GJASE MU KTHY -> holdIds: number[];
}