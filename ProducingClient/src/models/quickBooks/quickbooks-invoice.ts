import { QuickBooksCustomerRef } from "./quickbooks-customerRef";
import { QuickBooksInvoiceLine } from "./quickbooks-invoiceline";

export interface QuickBooksInvoice {
    id: string;
    syncToken: string;
    docNumber: string;
    invoiceDate: string;
    totalAmount: number;
    balance: number;
    currency: string;
    customerRef: QuickBooksCustomerRef;
    line: QuickBooksInvoiceLine[];
}