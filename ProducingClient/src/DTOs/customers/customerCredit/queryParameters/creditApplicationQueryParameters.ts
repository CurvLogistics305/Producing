import { PagedQueryParametersBase } from "src/models/queryParameters/pagedQueryParametersBase";

export interface CreditApplicationQueryParameters extends PagedQueryParametersBase {
    customerName?: string;
    creditStatusId?: number;
    // submittedDateFrom?: Date;
    // submittedDateTo?: Date;
    submittedDateFrom?: Date;
    submittedDateTo?: Date;
}