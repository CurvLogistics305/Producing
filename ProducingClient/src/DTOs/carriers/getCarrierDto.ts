import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";
import { GetAccountDto } from "../accounts/getAccountDto";
import { GetContactInfoDto } from "../contacts/contactInfo/getContactInfoDto";
import { GetContactOwnerDto } from "../contacts/contactOwner/getContactOwnerDto";
import { GetCustomerContactDto } from "../customers/customerContact/getCustomerContactDto";
import { GetBusinessClaimDto } from "../insurances/businessClaim/getBusinessClaimDto";
import { GetBillingDto } from "../payments/billing/getBillingDto";
import { GetUserDto } from "../user/getUserDto";
import { GetAuthorityDto } from "./authority/getAuthorityDto";
import { GetCarrierStatusDto } from "./carrierStatus/getCarrierStatusDto";
import { GetCarrierContactDto } from "./carrierContact/getCarrierContactDto";
import { GetAddressDto } from "../contacts/address/getAddressDto";
import { GetEmailDto } from "../contacts/email/getEmailDto";
import { GetPhoneDto } from "../contacts/phone/getPhoneDto";

export interface GetCarrierDto extends BaseEntityDto {
    carrierId: number;
    name: string;

    carrierStatusId?: number;
    carrierStatus: GetCarrierStatusDto | null;

    federalEIN: string;
    arb: string;
    type: string;
    mcNumber: string;
    dotNumber: string;
    vatNumber: string;

    claimId?: number | null;
    claim?: GetBusinessClaimDto | null;

    billingId?: number | null;
    billing?: GetBillingDto | null;

    parentAccountId?: number | null;
    parentAccount?: GetAccountDto | null;

    authorityId?: number | null;
    authority?: GetAuthorityDto | null;

    imageUrl?: string;

    carrierContacts: GetCarrierContactDto[];
    contactInfoIds: number[];
    contactInfos: GetContactInfoDto[];

    addressIds: number[];
    addresses: GetAddressDto[];

    emailIds: number[];
    emails: GetEmailDto[];

    phoneIds: number[];
    phones: GetPhoneDto[];

    scacIds: string[];
    equipmentIds: number[];
    insuranceIds: string[];
    modeIds: number[];
    carrierServiceIds: string[];
    allowedCurrencyIds: number[];
    offerContactIds: number[];
}