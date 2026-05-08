export interface GetPackageDto {
    packageId: number;
    height: number;
    width: number;
    length: number;
    unit: string;
    packageUnit: string;
    qty: number;
    ti: number;
    high: number;
    isBaseUnit: boolean;
    isStackable: boolean;
    maxStackCount: number;
    nmfc: string;
    nmfcSub: string;
    freightClass: string;
    packageValueId: number;
    temperatureId: number;
    packageVolumeId: number;
    productDetailIds?: number[]; // Optional, as they are collections
    weightIds?: number[];        // Optional, as they are collections
    deleted: boolean;
}