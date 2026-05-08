export interface CreatePaymentDto {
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