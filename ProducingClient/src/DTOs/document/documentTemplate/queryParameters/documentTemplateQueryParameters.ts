import { PagedQueryParametersBase } from "src/models/queryParameters/pagedQueryParametersBase";

export interface DocumentTemplateQueryParameters extends PagedQueryParametersBase {
    name?: string;
    templateCode?: string;
    isActive?: boolean;
}