import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";

export interface UpdateReportPermissionDto extends BaseEntityDto {
    reportPermissionId: number;
    reportId: number;
    userId: string;
    roleNamesCsv: string;
    permissionType: string;
    isGranted: boolean;
}