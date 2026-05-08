import { QuickBooksSalesItemLineDetails } from "./quickbooks-salesItemLineDetail";

export interface QuickBooksInvoiceLine {
    // LineNum: number;
    // Amount: number;
    // Description: string;
    // DetailType: string;
    // SalesItemLineDetail: {
    //     ItemRef: {
    //         value: string;
    //         name: string;
    //     };
    // };
    id: string;
    lineNum: number;
    description: string;
    amount: number;
    detailType: string;
    salesItemLineDetail: QuickBooksSalesItemLineDetails;
}