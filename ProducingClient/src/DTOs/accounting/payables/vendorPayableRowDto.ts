import { VendorPaymentHistoryDto } from './vendorPaymentHistoryDto';

export interface VendorPayableRowDto {
    orderId: number;
    orderProductId: number;
    documentNumber: number | null;

    shipDate: string;

    vendorId: number | null;
    vendorName: string;

    referenceNumber?: string | null;

    amount: number;
    originalAmount: number;

    dueDate?: string | null;

    description?: string | null;

    isPaid: boolean;
    checkNumber: string | null;
    paidDate: string | null;
    discount: number | null;
    amountPaid: number | null;
    payments: VendorPaymentHistoryDto[];
    constituentOrderProductIds: number[];
}
