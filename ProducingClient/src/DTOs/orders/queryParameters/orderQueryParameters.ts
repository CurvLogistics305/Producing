import { PagedQueryParametersBase } from "src/models/queryParameters/pagedQueryParametersBase";

export interface OrderQueryParameters extends PagedQueryParametersBase {
    legacyPo?: number | null;

    poNumber?: number;

    customId?: string;
    orderStatusId?: number;

    buyerCustomerId?: number;
    growerCustomerId?: number;

    carrierId?: number;

    isReceived?: boolean;

    customerPoNumber?: string;
    shipperPoNumber?: string;

    scopedUserId?: string;
}

//SAMPLE USE:
// const params: OrderQueryParameters = {
//   pageNumber: 1,
//   pageSize: 20,
//   sortBy: 'CreatedDate',
//   sortDirection: 'desc'
// };


