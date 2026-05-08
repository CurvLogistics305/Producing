export interface GetPaymentDto {
    paymentId: number;
    paymentStatusId: number;
    amount: number;
    totalAmount: number;
    totalFee: number;
    paymentDate: Date;
    invoiceId: number;
    paymentMethodId: number;
    paymentTermId: number;
    notes: string;

    feeIds: number[];
}