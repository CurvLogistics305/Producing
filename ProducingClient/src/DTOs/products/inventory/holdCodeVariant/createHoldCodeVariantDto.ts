export interface CreateHoldCodeVariantDto {
    qty: number;
    holdCodeId: number;
    inventoryId: number;
    qtyUnitIds: number[];
    weightIds: number[];
}