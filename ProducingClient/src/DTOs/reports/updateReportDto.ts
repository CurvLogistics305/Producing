import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";

export interface UpdateReportDto extends BaseEntityDto {
    reportId: number;
    name: string;
    category: string;
    description: string;
    dataSource: string;
    dataSourceType: string;
    outputType: string;
    isActive: boolean;
}