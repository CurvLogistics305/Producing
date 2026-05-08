import { CreateDocumentTemplateDto } from "./createDocumentTemplateDto";

export type UpdateDocumentTemplateDto =
    CreateDocumentTemplateDto & { version?: number; isActive?: boolean };
