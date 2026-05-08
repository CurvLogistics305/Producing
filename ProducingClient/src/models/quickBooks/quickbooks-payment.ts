import { QuickBooksPaymentLine } from "./quickbooks-paymentLine";

export interface QuickBooksPayment {
    id: string;
    syncToken: string;
    paymentDate: string;
    amount: number;
    currency: string;
    line: QuickBooksPaymentLine[];
}