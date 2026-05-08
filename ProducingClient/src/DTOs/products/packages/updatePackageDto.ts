export interface UpdatePackageDto {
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
    deleted: boolean;
}