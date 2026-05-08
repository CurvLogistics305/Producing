import { ReceivablePaymentHistoryDto } from './receivablePaymentHistoryDto';

export interface ReceivableRowDto {
  orderId: number;
  legacyPO: number | null;
  shipDate: string;
  buyerCustomerId: number | null;
  buyerCustomerName: string;
  totalAmount: number;
  isReceived: boolean;
  receivedCheckNumber: string | null;
  receivedDate: string | null;
  receivedDiscount: number | null;
  amountReceived: number | null;
  payments: ReceivablePaymentHistoryDto[];
}
