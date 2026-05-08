export interface GetAssetDto {
    assetId: number;
    name: string;
    customId: string;
    vin: string;
    description: string;
    assetNumber: string;

    shipmentId: number;
    assetTypeId: number;
    licenseId: number;
    equipmentId: number;
    accountId: number;
    movementStatusId: number;
    vehicleInfoId: number;
    trackingId: number;

    availabilityStatus: string;
    ownership: string;
    provider: string;
    mode: string;
    mmsi: string;
    imo: string;
    vesselName: string;
    mbl: string;
    containerNumber: string;

    devicecIds: string[];
}