import { PagedQueryParametersBase } from "src/models/queryParameters/pagedQueryParametersBase";

export interface DocumentQueryParameters extends PagedQueryParametersBase {
    title?: string;
    docTypeId?: number;
}