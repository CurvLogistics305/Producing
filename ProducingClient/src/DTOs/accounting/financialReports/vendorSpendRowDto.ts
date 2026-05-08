export interface VendorSpendRowDto {
  vendorId: number | null;
  vendorName: string;
  lineCount: number;
  totalCost: number;
  totalPaid: number;
  totalOutstanding: number;
  avgDaysToPay: number | null;
}
