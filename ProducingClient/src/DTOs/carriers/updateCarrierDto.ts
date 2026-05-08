import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";
import { CreateOrSelectAccountDto } from "../accounts/createOrSelectAccountDto";
import { CreateOrSelectBusinessClaimDto } from "../insurances/businessClaim/createOrSelectBusinessClaimDto";
import { CreateOrSelectAuthorityDto } from "./authority/createOrSelectAuthorityDto";

export interface UpdateCarrierDto extends BaseEntityDto {
    name: string;
    carrierStatusId?: number;

    federalEIN: string;
    arb: string;
    type: string;
    mcNumber: string;
    dotNumber: string;
    vatNumber: string;

    claimId: number;
    billingId: number;
    claim?: CreateOrSelectBusinessClaimDto | null;

    parentAccountId?: number | null;
    parentAccount?: CreateOrSelectAccountDto | null;
    authorityId?: number | null;
    authority?: CreateOrSelectAuthorityDto | null;

    imageUrl?: string;

    contactInfoIds: number[];
    addressIds: number[];
    emailIds: number[];
    phoneIds: number[];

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
