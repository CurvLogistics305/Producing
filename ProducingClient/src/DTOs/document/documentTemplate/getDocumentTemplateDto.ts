import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";

// export interface GetDocumentTemplateDto extends BaseEntityDto {
//     documentTemplateId: number;
//     name: string;
//     templateCode: string;   // 'BOL' | 'INVOICE' ...
//     version: number;
//     cssContent?: string | null;
//     schemaJson?: string | null;  // drives form fields
//     isActive: boolean;
// }

export interface GetDocumentTemplateDto extends BaseEntityDto {
    documentTemplateId: number;
    name: string;
    templateCode: string;
    version: number;
    htmlContent: string;
    cssContent?: string | null;
    schemaJson?: string | null;
    isActive: boolean;
}