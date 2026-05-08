import { ReceivableRowDto } from './receivableRowDto';

export interface ReceivableCustomerGroupDto {
  customerId: number | null;
  customerName: string;
  rows: ReceivableRowDto[];
  totalAmount: number;
  totalOriginal: number;
  totalReceived: number;
  totalOutstanding: number;
}
