import { BaseEntityDto } from 'src/models/baseDTO/baseEntityDto';

export interface UpdateDocumentDto extends BaseEntityDto {
    title: string;
    docTypeId: number;
    fileIds: string[];
}