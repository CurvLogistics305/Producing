
import { BaseEntityDto } from './../../models/baseDTO/baseEntityDto';
import { GetReportFilterDto } from './reportFilter/getReportFilterDto';
import { GetReportPermissionDto } from './reportPermission/getReportPermissionDto';
import { GetReportTemplateDto } from './reportTemplate/getReportTemplateDto';

export interface GetReportDto extends BaseEntityDto {
    reportId: number;
    name: string;
    category: string;
    description: string;
    dataSource: string;
    dataSourceType: string;
    outputType: string;
    isActive: boolean;

    filters: GetReportFilterDto[];
    templates: GetReportTemplateDto[];
    permissions: GetReportPermissionDto[];
}