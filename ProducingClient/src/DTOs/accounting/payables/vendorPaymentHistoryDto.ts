export interface VendorPaymentHistoryDto {
    paymentId: number;
    amount: number;
    checkNumber: string | null;
    paidDate: string;
    notes: string | null;
    createdAt: string;
}
