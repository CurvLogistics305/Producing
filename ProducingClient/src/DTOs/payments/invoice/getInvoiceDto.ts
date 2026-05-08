export interface GetInvoiceDto {
    invoiceId: number;
    status: string;
    invoiceNumber: string;
    amount: number;
    deductionAmount: number;
    orderId: number;
    orderCustomId: string;
    salesCostWeight: number;
    grossNetPallet: number;
    marginProfitCartons: number;
    invoiceDate: Date;
    dueDate: Date;
    isFullyPaid: boolean;
    documentId: number;
    paymentIds: number[];
}