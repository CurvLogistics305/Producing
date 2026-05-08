import { CreateAccountDetailDto } from "../accounts/accountDetail/createAccountDetailDto";
import { CreateOrSelectAccountDto } from "../accounts/createOrSelectAccountDto";
import { GetContactInfoDto } from "../contacts/contactInfo/getContactInfoDto";
import { GetContactOwnerDto } from "../contacts/contactOwner/getContactOwnerDto";
import { GetCustomerContactDto } from "../customers/customerContact/getCustomerContactDto";
import { CreateOrSelectBusinessClaimDto } from "../insurances/businessClaim/createOrSelectBusinessClaimDto";
import { GetBillingDto } from "../payments/billing/getBillingDto";
import { CreateOrSelectAuthorityDto } from "./authority/createOrSelectAuthorityDto";

export interface CreateCarrierDto {
    name: string;
    carrierStatusId?: number;

    federalEIN: string;
    arb: string;
    type: string;
    mcNumber: string;
    dotNumber: string;
    vatNumber: string;

    claimId?: number | null;
    claim?: CreateOrSelectBusinessClaimDto | null;

    billingId?: number | null;
    billing?: GetBillingDto | null;

    parentAccountId?: number | null;
    parentAccount?: CreateOrSelectAccountDto | null;

    authorityId?: number | null;
    authority?: CreateOrSelectAuthorityDto | null;

    //parentAccount?: GetAccountDto | null;
    accountDetail?: CreateAccountDetailDto | null;

    // authority?: GetAuthorityDto | null;

    imageUrl?: string;

    contactInfoIds: number[];

    scacIds: string[];
    equipmentIds: number[];
    insuranceIds: string[];
    paymentMethodIds: number[];
    paymentTermIds: number[];
    modeIds: number[];
    carrierServiceIds: string[];
    allowedCurrencyIds: number[];
    offerContactIds: number[];
}