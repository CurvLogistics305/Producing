import { PagedQueryParametersBase } from "src/models/queryParameters/pagedQueryParametersBase";

export interface DocumentInstanceQueryParameters extends PagedQueryParametersBase {
    title?: string;
    status?: string;
    documentTemplateId?: number;
    orderId?: number;
    shipmentId?: number;
    customerId?: number;

    customerCreditApplicationId?: number;

    mode?: string;
}