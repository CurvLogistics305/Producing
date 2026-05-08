import { VendorPayableRowDto } from "./vendorPayableRowDto";

export interface VendorPayableGroupDto {
    vendorId: number | null;
    vendorName: string;

    rows: VendorPayableRowDto[];

    totalAmount: number;
    totalOriginal: number;
    totalPaid: number;
    totalRemaining: number;
}
