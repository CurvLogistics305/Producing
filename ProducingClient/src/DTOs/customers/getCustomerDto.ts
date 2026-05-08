import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";
import { GetAccountDto } from "../accounts/getAccountDto";
import { GetContactInfoDto } from "../contacts/contactInfo/getContactInfoDto";
import { GetContactOwnerDto } from "../contacts/contactOwner/getContactOwnerDto";
import { GetUserDto } from "../user/getUserDto";
import { GetCustomerContactDto } from "./customerContact/getCustomerContactDto";
import { GetCustomerStatusDto } from "./customerStatus/getCustomerStatusDto";
import { GetAddressDto } from "../contacts/address/getAddressDto";
import { GetEmailDto } from "../contacts/email/getEmailDto";
import { GetPhoneDto } from "../contacts/phone/getPhoneDto";
import { GetCustomerRoleDto } from "./customerRoles/getCustomerRoleDto";

export interface GetCustomerDto extends BaseEntityDto {
  customerId: number;
  name: string;

  roleIds: number[];
  roles: GetCustomerRoleDto[];

  taxId: string;

  balance?: number | null;

  customerStatusId: number;
  customerStatus: GetCustomerStatusDto;

  paysUnloading: boolean;
  autoInvoice: boolean;

  invoiceWithoutDocument: boolean;

  extraInformation?: string;

  parentAccountId?: number; // Optional
  parentAccount: GetAccountDto;

  imageUrl: string;

  contactInfoIds: number[];

  customerContacts: GetCustomerContactDto[];

  addressIds: number[];
  addresses: GetAddressDto[];

  emailIds: number[];
  emails: GetEmailDto[];

  phoneIds: number[];
  phones: GetPhoneDto[];

  commissionIds: number[];
  customerGroupIds: number[]; //User groups associated with the shipment.
  billingIds: number[];
  allowedCurrencyIds: number[];
}

// customerContactId: number;
// customerContact: GetCustomerContactDto;

// contactOwnerId: number;
// contactOwner: GetContactOwnerDto;

// contactInfoId: number;
// contactInfo: GetContactInfoDto;

// customerPO: string;

// authorId: string;
// author: GetUserDto;

// updateAuthorId: string;
// updateAuthor: GetUserDto;

// createdDate: Date;
// lastUpdatedOn: Date;