export interface UpdateReportFilterDto {
    reportFIlterId: number;
    reportId: number;
    name: string;
    label: string;
    type: string;
    isRequired: boolean;
    defaultValue: string;
    dataSource: string;
    displayOrder: number;
}