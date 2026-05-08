export interface CreateReportFilterDto {
    reportId: number;
    name: string;
    label: string;
    type: string;
    isRequired: boolean;
    defaultValue: string;
    dataSource: string;
    displayOrder: number;
}