export interface CreateReportDto {
    name: string;
    category: string;
    description: string;
    dataSource: string;
    dataSourceType: string;
    outputType: string;
    isActive: boolean;
}