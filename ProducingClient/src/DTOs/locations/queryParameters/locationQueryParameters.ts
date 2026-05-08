import { PagedQueryParametersBase } from "src/models/queryParameters/pagedQueryParametersBase";

export interface LocationQueryParameters extends PagedQueryParametersBase {
    // text filters
    name?: string;
    city?: string;
    state?: string;
    loCode?: string;
    locationType?: string;
    ltlShipmentService?: string;

    // ids
    contactInfoId?: number;

    // booleans
    crossDock?: boolean;
    coldStorage?: boolean;
    warehouse?: boolean;
    useApptAsDwellTime?: boolean;
}