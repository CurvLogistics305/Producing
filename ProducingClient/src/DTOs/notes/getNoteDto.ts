import { BaseEntityDto } from 'src/models/baseDTO/baseEntityDto';

export interface GetNoteDto extends BaseEntityDto {
    noteId: number;
    content: string;
    orderId: number;
}
