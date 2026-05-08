import { GetContactInfoDto } from "src/DTOs/contacts/contactInfo/getContactInfoDto";

export interface GetBusinessClaimDto {
    claimId: number;
    claimName: string;
    description: string;
    faxNumber: string;

    contactInfoId: number; //BillingContact -> getById() te ContactInfo services/api
    contactInfo?: GetContactInfoDto;
}