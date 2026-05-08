export interface CreateInventoryDto {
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
}