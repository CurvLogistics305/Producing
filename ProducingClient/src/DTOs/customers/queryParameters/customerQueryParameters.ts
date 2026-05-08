import { PagedQueryParametersBase } from "src/models/queryParameters/pagedQueryParametersBase";

export interface CustomerQueryParameters extends PagedQueryParametersBase {
    name: string;
    customerStatusId?: number;
    // customerPo: string;
    taxId: string;
}