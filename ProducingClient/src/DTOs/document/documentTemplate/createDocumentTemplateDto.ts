import { GetDocumentTemplateDto } from "./getDocumentTemplateDto";

// export interface CreateDocumentTemplateDto extends Omit<GetDocumentTemplateDto,
//     'documentTemplateId' | 'isActive' | 'version'> {
//     version?: number;
//     isActive?: boolean;
// }
export interface CreateDocumentTemplateDto {
    name: string;
    templateCode: string;
    version: number;
    htmlContent: string;
    cssContent?: string | null;
    schemaJson?: string | null;
    isActive: boolean;
}