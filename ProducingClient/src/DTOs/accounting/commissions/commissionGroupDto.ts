import { CommissionRowDto } from "./commissionRowDto";

export interface CommissionGroupDto {
    salesPersonId: string;
    salesPersonName: string;

    rows: CommissionRowDto[];

    totalCommission: number;
}