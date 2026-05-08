import { PagedQueryParametersBase } from "src/models/queryParameters/pagedQueryParametersBase";

export interface SalesPeopleQueryParameters extends PagedQueryParametersBase {

    // optional
    isActive?: boolean;
}