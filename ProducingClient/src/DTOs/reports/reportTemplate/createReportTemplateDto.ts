export interface CreateReportTemplateDto {
    reportId: number;
    templateName: string;
    fileId: string;
    templateEngine: string;
    isDefault: boolean;
}