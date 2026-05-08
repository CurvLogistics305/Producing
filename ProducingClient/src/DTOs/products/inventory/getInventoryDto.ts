export interface GetInventoryDto {
    inventoryId: number;
    customId: string;
    lotNumber: string;
    isDepleted: boolean;
    lotCode: string;
    lotLocation: string;
    qualityCode: string;
    customerId: number;
    locationId: number;
    productId: number;
    inventoryDateIds: number[];
    variantIds: number[];
    holdCodeVariantIds: number[];

    deleted: boolean;
}