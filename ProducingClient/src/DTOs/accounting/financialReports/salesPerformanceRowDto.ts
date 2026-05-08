export interface SalesPerformanceRowDto {
  salesPersonId: string;
  salesPersonName: string;
  orderCount: number;
  revenue: number;
  cogs: number;
  grossProfit: number;
  grossMarginPct: number;
  commissionRate: number;
  commissionAmount: number;
}
