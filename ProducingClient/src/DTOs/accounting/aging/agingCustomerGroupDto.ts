import { AgingRowDto } from "./agingRowDto";

export interface AgingCustomerGroupDto {
    customerId: number;
    customerName: string;

    rows: AgingRowDto[];

    total_0_30: number;
    total_31_45: number;
    total_46_60: number;
    total_61_90: number;
    total_91_Plus: number;

    totalOutstanding: number;
}
