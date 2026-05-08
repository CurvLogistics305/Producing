import { PagedQueryParametersBase } from "src/models/queryParameters/pagedQueryParametersBase";

export interface CarrierQueryParameters extends PagedQueryParametersBase {
    name: string;
    carrierStatusId?: number;
    federalEIN: string;
    arb: string;
    mcNumber: string;
    dotNumber: string;
    vatNumber: string;
}