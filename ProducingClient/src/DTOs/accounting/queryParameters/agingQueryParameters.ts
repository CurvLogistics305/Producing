import { PagedQueryParametersBase } from "src/models/queryParameters/pagedQueryParametersBase";

export interface AgingQueryParameters extends PagedQueryParametersBase {
    buyerCustomerId?: number;
    invoiceNumber?: string;
}