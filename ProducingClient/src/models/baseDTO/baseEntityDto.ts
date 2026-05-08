import { GetUserDto } from "src/DTOs/user/getUserDto";

export interface BaseEntityDto {
    createdById: string;
    createdBy?: GetUserDto;

    updatedById: string;
    updatedBy?: GetUserDto;

    createdDate: Date;
    lastUpdatedOn?: Date;
}
