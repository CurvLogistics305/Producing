import { BaseEntityDto } from 'src/models/baseDTO/baseEntityDto';
import { GetDocTypeDto } from './docType/getDocTypeDto';

export interface GetDocumentDto extends BaseEntityDto {
    documentId: number;
    title: string;

    docTypeId: number;
    docType?: GetDocTypeDto;

    fileIds: string[];
    fileCount: number;
}