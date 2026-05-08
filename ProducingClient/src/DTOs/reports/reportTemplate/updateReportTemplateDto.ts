import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";

export interface UpdateReportTemplateDto extends BaseEntityDto {
    reportTemplateId: number;
    reportId: number;
    templateName: string;
    fileId: string;
    templateEngine: string;
    isDefault: boolean;
}