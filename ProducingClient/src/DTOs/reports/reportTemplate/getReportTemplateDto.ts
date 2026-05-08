import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";

export interface GetReportTemplateDto extends BaseEntityDto {
    reportTemplateId: number;
    reportId: number;
    templateName: string;
    fileId: string;
    templateEngine: string;
    isDefault: boolean;
}