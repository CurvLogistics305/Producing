export interface UpdateInventoryDateDto {
    type: string;
    value: string;
    inventoryId: number;
    deleted: boolean;
}