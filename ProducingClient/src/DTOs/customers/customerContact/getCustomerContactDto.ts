import { GetContactInfoDto } from "src/DTOs/contacts/contactInfo/getContactInfoDto";

export interface GetCustomerContactDto {
  customerContactId: number;
  name: string;

  contactInfoId: number;
  contactInfo?: GetContactInfoDto;
}
