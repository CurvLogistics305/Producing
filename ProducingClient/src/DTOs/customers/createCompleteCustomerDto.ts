import { CreateAccountDetailDto } from "../accounts/accountDetail/createAccountDetailDto";
import { CreateAccountDto } from "../accounts/createAccountDto";
import { GetAddressDto } from "../contacts/address/getAddressDto";
import { CreateContactOwnerDto } from "../contacts/contactOwner/createContactOwnerDto";
import { GetEmailDto } from "../contacts/email/getEmailDto";
import { GetPhoneDto } from "../contacts/phone/getPhoneDto";
import { CreateCustomerContactDto } from "./customerContact/createCustomerContactDto";

export interface CreateCompleteCustomerDto {
    name: string;
    roleIds: number[];
    taxId: string;
    customerStatusId: number;
    paysUnloading: boolean;
    autoInvoice: boolean;
    invoiceWithoutDocument: boolean;
    extraInformation?: string;
    // customerPO: string;
    imageUrl?: string;

    createdById: string;

    // contactInfoId: number | null;
    contactInfoIds: number[];

    addressIds: number[];
    addresses: GetAddressDto[];

    emailIds: number[];
    emails: GetEmailDto[];

    phoneIds: number[];
    phones: GetPhoneDto[];

    // customerContact: CreateCustomerContactDto;
    // contactOwner: CreateContactOwnerDto;

    account?: CreateAccountDto;
    accountDetail?: CreateAccountDetailDto;
}