import { CreateOrSelectAccountDto } from "../accounts/createOrSelectAccountDto";
import { GetAddressDto } from "../contacts/address/getAddressDto";
import { CreateContactOwnerDto } from "../contacts/contactOwner/createContactOwnerDto";
import { GetEmailDto } from "../contacts/email/getEmailDto";
import { GetPhoneDto } from "../contacts/phone/getPhoneDto";
import { CreateCustomerContactDto } from "../customers/customerContact/createCustomerContactDto";
import { CreateOrSelectBusinessClaimDto } from "../insurances/businessClaim/createOrSelectBusinessClaimDto";
import { CreateBillingDto } from "../payments/billing/createBillingDto";
import { CreateOrSelectAuthorityDto } from "./authority/createOrSelectAuthorityDto";

export interface CreateCompleteCarrierDto {
    name: string;
    carrierStatusId?: number;

    federalEIN: string;
    arb: string;
    type: string;
    mcNumber: string;
    dotNumber: string;
    vatNumber: string;

    imageUrl?: string;

    createdById: string;

    claim: CreateOrSelectBusinessClaimDto | null;

    billing?: CreateBillingDto | null;

    contactInfoIds: number[];

    addressIds: number[];
    addresses: GetAddressDto[];

    emailIds: number[];
    emails: GetEmailDto[];

    phoneIds: number[];
    phones: GetPhoneDto[];

    parentAccount: CreateOrSelectAccountDto | null;

    authority: CreateOrSelectAuthorityDto | null;

    // (Remaining nav props)
    // scacIds: number[] | null;
    // equipmentIds: number[] | null;
    // insuranceIds: number[] | null;
    // paymentMethodIds: number[] | null;
    // paymentTermIds: number[] | null;
    // modeIds: number[] | null;
    // carrierServiceIds: number[] | null;
    // allowedCurrencyIds: number[] | null;
    // offerContactIds: number[] | null;
}