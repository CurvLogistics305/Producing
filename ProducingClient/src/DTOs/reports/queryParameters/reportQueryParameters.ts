import { PagedQueryParametersBase } from "src/models/queryParameters/pagedQueryParametersBase";

export interface ReportQueryParameters extends PagedQueryParametersBase {
    category: string;
    isActive?: boolean;
}