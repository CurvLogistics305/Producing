export interface UpdateInvoiceDto {
    status: string;
    invoiceNumber: string;
    amount: number;
    deductionAmount: number;
    orderId: number;
    salesCostWeight: number;
    grossNetPallet: number;
    marginProfitCartons: number;
    invoiceDate: Date;
    dueDate: Date;
    isFullyPaid: boolean;
    documentId: number;
}