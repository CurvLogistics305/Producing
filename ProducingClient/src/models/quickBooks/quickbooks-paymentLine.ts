import { QuickBooksPaymentLineDetail } from "./quickbooks-paymentLineDetail";

export interface QuickBooksPaymentLine {
    id: string;
    description: string;
    amount: number;
    detailType: string;
    paymentLineDetail: QuickBooksPaymentLineDetail;
}