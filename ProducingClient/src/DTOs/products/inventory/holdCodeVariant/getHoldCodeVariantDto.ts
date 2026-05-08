export interface GetHoldCodeVariantDto {
    holdCodeVariantId: number;
    qty: number;
    holdCodeId: number;
    inventoryId: number;
    qtyUnitIds: number[];
    weightIds: number[];
}