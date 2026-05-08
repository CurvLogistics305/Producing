import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";

export interface UpdateContactInfoDto extends BaseEntityDto {
    name: string;
    title?: string;
    nickName?: string;
    dateOfBirth?: Date | null;
}