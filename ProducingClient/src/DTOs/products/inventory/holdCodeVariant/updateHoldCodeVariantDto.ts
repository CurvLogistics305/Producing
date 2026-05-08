export interface UpdateHoldCodeVariantDto {
    qty: number;
    holdCodeId: number;
    inventoryId: number;
    qtyUnitIds: number[];
    weightIds: number[];
}