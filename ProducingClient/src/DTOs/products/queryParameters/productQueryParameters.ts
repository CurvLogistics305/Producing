import { PagedQueryParametersBase } from "src/models/queryParameters/pagedQueryParametersBase";

export interface ProductQueryParameters extends PagedQueryParametersBase {
    customId: string;
    name: string;
    description: string;
    note: string;
    productStatusId?: number;
    categoryId?: number;
    countryId?: number;
    identification: string;
    lotNumber: string;
    shippingName: string;
    lineItemNumber: string;
    nmfc: string;
    nmfcSub: string;
    ref: string;
    hazardClass: string;
    hasExceptions?: boolean;
    packingGroup: string;
    price?: number;
    totalValue: number;
    catchWeightType: string;
    isOrganicCertified?: boolean;
    organicCertificationVerified?: boolean;
}