import { GetContactInfoDto } from "src/DTOs/contacts/contactInfo/getContactInfoDto";

export interface GetCarrierContactDto {
    carrierContactId: number;
    name: string;

    carrierId: number;

    contactInfoId: number;
    contactInfo: GetContactInfoDto;
}
