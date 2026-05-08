export interface CustomerPerformanceRowDto {
  customerId: number | null;
  customerName: string;
  orderCount: number;
  revenue: number;
  grossProfit: number;
  grossMarginPct: number;
  outstandingBalance: number;
  avgDaysToCollect: number | null;
  creditBalance: number;
}
