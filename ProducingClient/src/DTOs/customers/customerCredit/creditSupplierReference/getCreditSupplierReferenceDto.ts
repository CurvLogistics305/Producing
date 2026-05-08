export interface GetCreditSupplierReferenceDto {
    creditSupplierReferenceId: number;

    supplierName: string;
    supplierAddress?: string;
    city?: string;
    state?: string;

    customerCreditApplicationId: number;
}