import { QuickBooksInvoice } from "./quickbooks-invoice";

export interface QuickBooksInvoiceQueryResponse {
    queryResponse: {
        invoice: QuickBooksInvoice[];
    };
    time: string;
}