export interface GetVariantDto {
    variantId: number;
    qty: number;
    qtyType: string;
    type: string;
    weightId?: number;
    deleted: boolean;
}