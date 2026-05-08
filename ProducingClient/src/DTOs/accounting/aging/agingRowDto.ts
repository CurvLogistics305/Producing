export interface AgingRowDto {
    orderId: number;

    pickupNumber?: string;
    legacyPO?: number;
    customerPONumber?: string;
    shipDate?: string; // ISO date string

    amount: number;
    daysOld: number;

    bucket_0_30?: number;
    bucket_31_45?: number;
    bucket_46_60?: number;
    bucket_61_90?: number;
    bucket_91_Plus?: number;
}
