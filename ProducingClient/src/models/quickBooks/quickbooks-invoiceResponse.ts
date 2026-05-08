import { QuickBooksInvoice } from "./quickbooks-invoice";

export interface QuickBooksInvoiceResponse {
    queryResponse: {
        invoice: QuickBooksInvoice[];
    };
    time: string;
}