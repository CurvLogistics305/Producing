import { QuickBooksCurrencyRef } from "./quickbooks-currencyRef";

export interface QuickBooksPaymentLineDetail {
    totalAmt: number;
    currencyRef: QuickBooksCurrencyRef;
}