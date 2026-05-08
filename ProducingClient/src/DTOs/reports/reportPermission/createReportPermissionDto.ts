export interface CreateReportPermissionDto {
    reportId: number;
    userId: string;
    roleNamesCsv: string;
    permissionType: string;
    isGranted: boolean;
}