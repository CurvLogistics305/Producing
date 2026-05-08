import { GetContactInfoDto } from "../contactInfo/getContactInfoDto";

export interface GetContactOwnerDto {
    contactOwnerId: number;
    name: string;

    contactInfoId: number;
    contactInfo?: GetContactInfoDto;
}
